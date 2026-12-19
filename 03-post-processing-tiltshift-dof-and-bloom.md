# HD-2D Post-Processing Stack (Tilt-Shift Depth of Field + Selective Bloom)

To achieve the signature HD-2D miniature diorama aesthetic (*Octopath Traveler* / *Triangle Strategy*) without blurring your crisp 2D PixiJS v8 HUD, run **`pmndrs/postprocessing`** on the Three.js 3D pass **before** rendering the PixiJS v8 overlay.

---

## 1. Installation

```bash
npm install postprocessing
```

---

## 2. `src/hd2dPostProcessing.ts`

This module sets up a multi-effect `EffectComposer` with:
1. **`DepthOfFieldEffect`**: Blurs distant mountains and close foreground objects based on the player's distance from the camera, creating a tilt-shift miniature look.
2. **`SelectiveBloomEffect` / `BloomEffect`**: Adds a warm HDR glow to torches, fire spells, and emissive crystals (`luminanceThreshold: 1.0` so normal diffuse terrain does not glow).
3. **`VignetteEffect` & `ToneMappingEffect`**: Cinematic contrast and dark edges.

```typescript
import * as THREE from 'three';
import {
  BloomEffect,
  DepthOfFieldEffect,
  EffectComposer,
  EffectPass,
  RenderPass,
  ToneMappingEffect,
  ToneMappingMode,
  VignetteEffect,
} from 'postprocessing';

export interface HD2DPostProcessing {
  composer: EffectComposer;
  dofEffect: DepthOfFieldEffect;
  bloomEffect: BloomEffect;
  setFocusTarget: (worldPos: THREE.Vector3) => void;
  resize: (width: number, height: number) => void;
}

export function createHD2DPostProcessing(
  renderer: THREE.WebGLRenderer,
  scene: THREE.Scene,
  camera: THREE.PerspectiveCamera
): HD2DPostProcessing {
  // Use HalfFloatType for HDR bloom values above 1.0
  const composer = new EffectComposer(renderer, {
    frameBufferType: THREE.HalfFloatType,
  });

  const renderPass = new RenderPass(scene, camera);
  composer.addPass(renderPass);

  // 1. Tilt-Shift Miniature Depth of Field
  const dofEffect = new DepthOfFieldEffect(camera, {
    focusDistance: 0.0,
    focalLength: 0.045,
    bokehScale: 3.2,
    height: 480,
  });

  // 2. Selective HDR Bloom (only pixels with luminance > 1.0 glow)
  const bloomEffect = new BloomEffect({
    intensity: 1.35,
    luminanceThreshold: 1.0,
    luminanceSmoothing: 0.15,
    mipmapBlur: true,
  });

  // 3. Subtle Diorama Vignette
  const vignetteEffect = new VignetteEffect({
    eskil: false,
    offset: 0.22,
    darkness: 0.45,
  });

  // 4. ACES Filmic Tone Mapping inside the post-processing chain
  const toneMappingEffect = new ToneMappingEffect({
    mode: ToneMappingMode.ACES_FILMIC,
  });

  const effectPass = new EffectPass(
    camera,
    dofEffect,
    bloomEffect,
    vignetteEffect,
    toneMappingEffect
  );
  composer.addPass(effectPass);

  // Reusable target vector for dynamic focus tracking
  const focusTarget = new THREE.Vector3();
  dofEffect.target = focusTarget;

  return {
    composer,
    dofEffect,
    bloomEffect,
    setFocusTarget: (worldPos: THREE.Vector3) => {
      // Smoothly track the player's chest height so they stay razor-sharp
      focusTarget.set(worldPos.x, worldPos.y + 0.6, worldPos.z);
    },
    resize: (width: number, height: number) => {
      composer.setSize(width, height);
    },
  };
}
```

---

## 3. Making Fire, Magic & Crystals Trigger HDR Bloom

Because `luminanceThreshold` is set to `1.0`, standard lit sprites and terrain stay crisp without blooming. To make specific elements (such as torch flames, fire attacks, or glowing runes) emit bloom, set their material color multiplier above `1.0` (`toneMapped: false`):

```typescript
// Emissive HDR Flame Material that triggers Selective Bloom
const hdrFlameMaterial = new THREE.MeshBasicMaterial({
  map: flameTex,
  alphaTest: 0.5,
  transparent: false,
  side: THREE.DoubleSide,
  // Values > 1.0 push brightness above the bloom threshold
  color: new THREE.Color(2.2, 1.4, 0.6),
  toneMapped: false,
});
```

---

## 4. Integrating With the Shared Three.js + PixiJS v8 Loop

When using `EffectComposer`, set `threeRenderer.toneMapping = THREE.NoToneMapping` on the base renderer (since `ToneMappingEffect` handles it at the end of `EffectPass`), and keep `pixiRenderer.render()` **after** `composer.render(dt)` so UI text stays 100% immune to Depth of Field blur:

```typescript
// Base renderer setup
threeRenderer.toneMapping = THREE.NoToneMapping;

const postFX = createHD2DPostProcessing(threeRenderer, scene, camera);

// Inside window resize listener
window.addEventListener('resize', () => {
  const w = window.innerWidth;
  const h = window.innerHeight;
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
  threeRenderer.setSize(w, h);
  postFX.resize(w, h);
  pixiRenderer.resize(w, h);
});

// Inside animate() loop
function animate() {
  const dt = clock.getDelta();

  // Keep Depth of Field locked onto the player
  postFX.setFocusTarget(player.position);

  // PASS 1: Three.js 3D Scene + DoF + HDR Bloom
  threeRenderer.resetState();
  postFX.composer.render(dt);

  // PASS 2: Crisp 2D PixiJS v8 HUD on top (unaffected by DoF blur)
  pixiRenderer.resetState();
  pixiRenderer.render({ container: hudStage });

  requestAnimationFrame(animate);
}
```
