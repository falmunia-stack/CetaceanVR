# CetaceanVR Architecture

## Purpose

CetaceanVR is a Unity 6.4 framework for building immersive VR cetacean experiences for Meta Quest 3.

## Development branches

- `main`: stable, tested version.
- `develop`: active development.

## Core modules

### Core
Shared utilities, configuration assets and base classes.

### Environment
Ocean atmosphere, fog, lighting, particles, caustics and underwater rendering.

### Animals
Cetacean movement, animation, species configuration and behaviour.

### Audio
Spatial audio, vocalization playback and underwater soundscapes.

### Interaction
XR interaction, hotspots, hand/controller input and selection logic.

### UI
World-space information panels and educational interfaces.

### Editor
Unity editor tools: ocean builder, animal builder and museum builder.

## Rule

Unity native components are created in Unity or by stable editor tools. Runtime scripts should control parameters, not create complex scene components dynamically.
