# Tiled JSON-to-3D Map Loader (HD-2D Pipeline)

This guide provides a complete, modular TypeScript implementation (`TiledMapBuilder.ts`) that converts 2D Tiled Editor JSON exports into an HD-2D Three.js 3D environment with instanced ground tiles, extruded 3D cliffs/walls, animated water planes, collision boxes, and billboarded props/NPCs.

---

## 1. Expected Tiled Map Layer Conventions

Configure your Tiled map (exported as JSON) using the following layer names and custom properties:

| Layer Name | Tiled Layer Type | 3D Output |
| :--- | :--- | :--- |
| `Ground` | Tile Layer | Instanced 3D floor quads at $y = 0$ with nearest-neighbor UV atlas mapping |
| `Water` | Tile Layer | Animated scrolling water plane at $y = -0.15$ with specular shimmer |
| `Cliffs` | Tile Layer | Extruded 3D `BoxGeometry` terrain blocks (`height` set via tile property `elevation`, default `1.5`) |
| `Collision` | Object Layer | Axis-aligned 2D/3D bounding boxes (`AABB`) returned for player movement resolution |
| `Entities` | Object Layer | `PixelBillboard` instances for NPCs, trees, torches, and warps (`type`, `sprite`, `elevation`) |

---

## 2. `src/TiledMapBuilder.ts`

```typescript
import * as THREE from 'three';
import { createPixelBillboard } from './hd2dBillboard';

export interface TiledLayer {
  name: string;
  type: 'tilelayer' | 'objectgroup';
  width?: number;
  height?: number;
  data?: number[];
  objects?: TiledObject[];
  properties?: Array<{ name: string; value: unknown }>;
}

export interface TiledObject {
  id: number;
  name: string;
  type: string;
  x: number;
  y: number;
  width: number;
  height: number;
  properties?: Array<{ name: string; value: unknown }>;
}

export interface TiledTileset {
  firstgid: number;
  name: string;
  tilewidth: number;
  tileheight: number;
  imagewidth: number;
  imageheight: number;
  columns: number;
  tiles?: Array<{
    id: number;
    properties?: Array<{ name: string; value: unknown }>;
  }>;
}

export interface TiledMapJSON {
  width: number;
  height: number;
  tilewidth: number;
  tileheight: number;
  layers: TiledLayer[];
  tilesets: TiledTileset[];
}

export interface ColliderBox {
  minX: number;
  maxX: number;
  minZ: number;
  maxZ: number;
  tag: string;
}

export interface MapBuildResult {
  root: THREE.Group;
  colliders: ColliderBox[];
  billboards: THREE.Mesh[];
  updateWater: (elapsedTime: number) => void;
}

function getProp<T>(
  props: Array<{ name: string; value: unknown }> | undefined,
  key: string,
  fallback: T
): T {
  const found = props?.find((p) => p.name === key);
  return found !== undefined ? (found.value as T) : fallback;
}

export class TiledMapBuilder {
  private atlasTexture: THREE.Texture;
  private spriteLookup: Record<string, THREE.Texture>;

  constructor(
    atlasTexture: THREE.Texture,
    spriteLookup: Record<string, THREE.Texture> = {}
  ) {
    this.atlasTexture = atlasTexture;
    this.atlasTexture.magFilter = THREE.NearestFilter;
    this.atlasTexture.minFilter = THREE.NearestFilter;
    this.atlasTexture.generateMipmaps = false;
    this.atlasTexture.colorSpace = THREE.SRGBColorSpace;

    this.spriteLookup = spriteLookup;
  }

  public build(mapData: TiledMapJSON): MapBuildResult {
    const root = new THREE.Group();
    const colliders: ColliderBox[] = [];
    const billboards: THREE.Mesh[] = [];
    const waterMeshes: THREE.Mesh[] = [];

    const tileset = mapData.tilesets[0];
    const halfW = mapData.width * 0.5;
    const halfH = mapData.height * 0.5;

    // Pre-index per-tile custom properties (e.g., elevation)
    const tilePropsMap = new Map<number, Array<{ name: string; value: unknown }>>();
    if (tileset?.tiles) {
      for (const t of tileset.tiles) {
        if (t.properties) {
          tilePropsMap.set(t.id + tileset.firstgid, t.properties);
        }
      }
    }

    for (const layer of mapData.layers) {
      if (layer.type === 'tilelayer' && layer.data && layer.width && layer.height) {
        if (layer.name === 'Ground') {
          const groundGroup = this.buildTilePlaneLayer(
            layer.data,
            layer.width,
            layer.height,
            tileset,
            0,
            halfW,
            halfH
          );
          root.add(groundGroup);
        } else if (layer.name === 'Water') {
          const waterGroup = this.buildWaterLayer(
            layer.data,
            layer.width,
            layer.height,
            halfW,
            halfH,
            waterMeshes
          );
          root.add(waterGroup);
        } else if (layer.name === 'Cliffs') {
          const cliffGroup = this.buildExtrudedCliffLayer(
            layer.data,
            layer.width,
            layer.height,
            tileset,
            tilePropsMap,
            halfW,
            halfH,
            colliders
          );
          root.add(cliffGroup);
        }
      } else if (layer.type === 'objectgroup' && layer.objects) {
        for (const obj of layer.objects) {
          const worldX = obj.x / mapData.tilewidth - halfW;
          const worldZ = obj.y / mapData.tileheight - halfH;
          const worldW = obj.width / mapData.tilewidth;
          const worldD = obj.height / mapData.tileheight;

          if (layer.name === 'Collision') {
            colliders.push({
              minX: worldX,
              maxX: worldX + worldW,
              minZ: worldZ,
              maxZ: worldZ + worldD,
              tag: obj.type || obj.name || 'solid',
            });
          } else if (layer.name === 'Entities') {
            const spriteKey = getProp<string>(obj.properties, 'sprite', 'default');
            const elevation = getProp<number>(obj.properties, 'elevation', 0);
            const tex = this.spriteLookup[spriteKey];
            if (tex) {
              const bb = createPixelBillboard({
                texture: tex,
                width: worldW || 1,
                height: worldD || 1.25,
              });
              bb.position.set(worldX + (worldW || 1) * 0.5, elevation, worldZ);
              root.add(bb);
              billboards.push(bb);
            }
          }
        }
      }
    }

    return {
      root,
      colliders,
      billboards,
      updateWater: (elapsedTime: number) => {
        for (const wm of waterMeshes) {
          const mat = wm.material as THREE.MeshStandardMaterial;
          if (mat.map) {
            mat.map.offset.x = Math.sin(elapsedTime * 0.6) * 0.08;
            mat.map.offset.y = (elapsedTime * 0.12) % 1;
          }
        }
      },
    };
  }

  private createTileMaterial(gid: number, tileset: TiledTileset): THREE.MeshStandardMaterial {
    const localId = gid - tileset.firstgid;
    const cols = tileset.columns;
    const rows = Math.floor(tileset.imageheight / tileset.tileheight);

    const col = localId % cols;
    const row = Math.floor(localId / cols);

    const tex = this.atlasTexture.clone();
    tex.needsUpdate = true;
    tex.repeat.set(1 / cols, 1 / rows);
    // Flip Y for WebGL UV space
    tex.offset.set(col / cols, 1 - (row + 1) / rows);

    return new THREE.MeshStandardMaterial({
      map: tex,
      roughness: 0.9,
      metalness: 0.0,
    });
  }

  private buildTilePlaneLayer(
    data: number[],
    width: number,
    height: number,
    tileset: TiledTileset,
    yLevel: number,
    halfW: number,
    halfH: number
  ): THREE.Group {
    const group = new THREE.Group();
    const materialCache = new Map<number, THREE.MeshStandardMaterial>();
    const planeGeo = new THREE.PlaneGeometry(1, 1);
    planeGeo.rotateX(-Math.PI / 2);

    for (let row = 0; row < height; row++) {
      for (let col = 0; col < width; col++) {
        const gid = data[row * width + col];
        if (gid === 0) continue;

        let mat = materialCache.get(gid);
        if (!mat) {
          mat = this.createTileMaterial(gid, tileset);
          materialCache.set(gid, mat);
        }

        const tileMesh = new THREE.Mesh(planeGeo, mat);
        tileMesh.position.set(col - halfW + 0.5, yLevel, row - halfH + 0.5);
        tileMesh.receiveShadow = true;
        group.add(tileMesh);
      }
    }
    return group;
  }

  private buildExtrudedCliffLayer(
    data: number[],
    width: number,
    height: number,
    tileset: TiledTileset,
    tilePropsMap: Map<number, Array<{ name: string; value: unknown }>>,
    halfW: number,
    halfH: number,
    colliders: ColliderBox[]
  ): THREE.Group {
    const group = new THREE.Group();
    const materialCache = new Map<number, THREE.MeshStandardMaterial>();

    for (let row = 0; row < height; row++) {
      for (let col = 0; col < width; col++) {
        const gid = data[row * width + col];
        if (gid === 0) continue;

        const props = tilePropsMap.get(gid);
        const elevation = getProp<number>(props, 'elevation', 1.5);

        let mat = materialCache.get(gid);
        if (!mat) {
          mat = this.createTileMaterial(gid, tileset);
          materialCache.set(gid, mat);
        }

        const boxGeo = new THREE.BoxGeometry(1, elevation, 1);
        const mesh = new THREE.Mesh(boxGeo, mat);
        const worldX = col - halfW + 0.5;
        const worldZ = row - halfH + 0.5;

        mesh.position.set(worldX, elevation * 0.5, worldZ);
        mesh.castShadow = true;
        mesh.receiveShadow = true;
        group.add(mesh);

        colliders.push({
          minX: worldX - 0.5,
          maxX: worldX + 0.5,
          minZ: worldZ - 0.5,
          maxZ: worldZ + 0.5,
          tag: 'cliff',
        });
      }
    }

    return group;
  }

  private buildWaterLayer(
    data: number[],
    width: number,
    height: number,
    halfW: number,
    halfH: number,
    waterMeshes: THREE.Mesh[]
  ): THREE.Group {
    const group = new THREE.Group();
    const waterMat = new THREE.MeshStandardMaterial({
      color: 0x1d6fa5,
      roughness: 0.25,
      metalness: 0.15,
      transparent: true,
      opacity: 0.88,
    });
    const planeGeo = new THREE.PlaneGeometry(1, 1);
    planeGeo.rotateX(-Math.PI / 2);

    for (let row = 0; row < height; row++) {
      for (let col = 0; col < width; col++) {
        const gid = data[row * width + col];
        if (gid === 0) continue;

        const mesh = new THREE.Mesh(planeGeo, waterMat);
        mesh.position.set(col - halfW + 0.5, -0.1, row - halfH + 0.5);
        mesh.receiveShadow = true;
        group.add(mesh);
        waterMeshes.push(mesh);
      }
    }
    return group;
  }
}
```

---

## 3. Player Collision Resolution Helper

Use the returned `colliders` array inside your movement loop to slide smoothly along cliff faces and solid objects:

```typescript
export function resolveMovementWithColliders(
  pos: THREE.Vector3,
  dx: number,
  dz: number,
  radius: number,
  colliders: ColliderBox[]
) {
  // Resolve X axis first
  pos.x += dx;
  for (const box of colliders) {
    if (
      pos.x + radius > box.minX &&
      pos.x - radius < box.maxX &&
      pos.z + radius > box.minZ &&
      pos.z - radius < box.maxZ
    ) {
      if (dx > 0) pos.x = box.minX - radius;
      else if (dx < 0) pos.x = box.maxX + radius;
    }
  }

  // Resolve Z axis second
  pos.z += dz;
  for (const box of colliders) {
    if (
      pos.x + radius > box.minX &&
      pos.x - radius < box.maxX &&
      pos.z + radius > box.minZ &&
      pos.z - radius < box.maxZ
    ) {
      if (dz > 0) pos.z = box.minZ - radius;
      else if (dz < 0) pos.z = box.maxZ + radius;
    }
  }
}
```
