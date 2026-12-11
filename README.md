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
</p>

## References

**Datasets:**

- **Albedo Maps** [Nasa Blue Marble: Next Generation](https://science.nasa.gov/earth/earth-observatory/blue-marble-next-generation/base-map/)
- **Water Masks** [Nasa MODIS/Terra Land Water Mask](https://data.nasa.gov/dataset/modis-terra-land-water-mask-derived-from-modis-and-srtm-l3-global-250m-sin-grid-v061-55651?utm_source=chatgpt.com)

**Papers:**

- **Single Scattering Atmosphere:** S. Hillaire. "A Scalable and Production Ready Sky and Atmosphere Rendering Technique" [PDF](https://sebh.github.io/publications/egsr2020.pdf)
- **Multiple Importance Sampling:** Veach, E., & Guibas, L. J. (1995). *Optimally Combining Sampling Techniques for Monte Carlo Rendering*. [PDF](https://www.cs.jhu.edu/~misha/ReadingSeminar/Papers/Veach95.pdf)
- **Schlick Approximation:** Schlick, C. (1994). *An Inexpensive BRDF Model for Physically-Based Rendering*. *Computer Graphics Forum*. [PDF](https://wiki.jmonkeyengine.org/docs/3.8/tutorials/_attachments/Schlick94.pdf)
- **Diffuse BRDF:** Burley, B. (2012). *Physically-Based Shading at Disney* (SIGGRAPH Course Notes). [PDF](https://media.disneyanimation.com/uploads/production/publication_asset/48/asset/s2012_pbs_disney_brdf_notes_v3.pdf)
- **VNDF Sampling:** Eric Heitz (2018). "Sampling the GGX Distribution of Visible Normals", Journal of Computer Graphics Techniques (JCGT), Vol. 7, No. 4, pp. 1–13. [PDF](https://www.jcgt.org/published/0007/04/01/paper.pdf)

## License

This project is licensed under the [Apache-2.0](LICENSE).