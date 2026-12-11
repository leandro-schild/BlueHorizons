# BlueHorizons

<p align="center">
  <img src="Images/Screenshot 2026-12-11 223513.png" alt="BlueHorizons Render" width="100%" />
</p>

**BlueHorizons** is a real-time rendering engine of the earth. It contains global height maps, albedo maps and water masks
which are all partitioned into tiles. However, the project doesn't contain a texture streaming system which requires a
mininum of 24GB VRAM to run with the illustrated texture resolutions. If the mentioned requirement is not met,
**GPU crashes** could occur.

## Features

- Unidirectional Path Tracing
- Cook-Torrance BRDF
- Multiple Importance Sampling
- Direct Light Sampling
- Rayleigh/Mie Single Scattering
- Volumetric Water Light Attenuation
- Global Water Masks/Height Maps/Albedo Maps

> **Note:** Cloud's are currently not working properly at the current build

## Future Work & Known Limiations

- Fixed Clouds
- Texture Streaming
- Atmospheric Multiple Scattering
- Water Mulitple Scattering
- Moon

## Gallery

<p align="center">
  <img src="Images/Screenshot 2026-07-08 005721.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-12 010021.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-18 224720.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-20 002154.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-20 040053.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-12-11 223513.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-20 032433.png" alt="BlueHorizons Render" width="100%" />
	https://github.com/leandro-schild/BlueHorizons/blob/main/Images/Himalayas%20Shades.mp4
</p>

## References

**Datasets:**

**Papers:**

## License

This project is licensed under the [Apache-2.0](LICENSE).