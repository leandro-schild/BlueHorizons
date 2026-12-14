# BlueHorizons

<p align="center">
  <img src="Images/Screenshot 2026-12-11 223513.png" alt="BlueHorizons Render" width="100%" />
</p>

**BlueHorizons** is a real-time rendering engine for Earth. It uses global height maps, albedo maps, and water masks, all partitioned into tiles.

Currently, the project does not implement a texture streaming system. Consequently, rendering at the illustrated texture resolutions requires a minimum of 24 GB of VRAM. Insufficient VRAM may result in GPU crashes.

## Features

- Unidirectional Path Tracing
- Cook-Torrance BRDF
- Multiple Importance Sampling
- Direct Light Sampling
- Rayleigh/Mie Single Scattering
- Volumetric Water Light Attenuation
- Global Water Masks, Height Maps, and Albedo Maps

> **Note:** Clouds are currently not working properly in this version.

## Future Work & Known Limitations

- Fixed Cloud Rendering
- Texture Streaming
- Atmospheric Multiple Scattering
- Water Multiple Scattering
- Moon Rendering

## Gallery

<p align="center">
  <img src="Images/Screenshot 2026-09-20 032433.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-12 010021.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-18 224720.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-20 040053.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-07-08 005721.png" alt="BlueHorizons Render" width="100%" /><br />
  <img src="Images/Screenshot 2026-09-20 002154.png" alt="BlueHorizons Render" width="100%" />
</p>

## References

### Datasets

- **Albedo Maps:** [NASA Blue Marble: Next Generation](https://science.nasa.gov/earth/earth-observatory/blue-marble-next-generation/base-map/)
- **Water Masks:** [NASA MODIS/Terra Land Water Mask](https://data.nasa.gov/dataset/modis-terra-land-water-mask-derived-from-modis-and-srtm-l3-global-250m-sin-grid-v061-55651)

### Papers

- **Single Scattering Atmosphere:** Hillaire, S. (2020). *A Scalable and Production Ready Sky and Atmosphere Rendering Technique*. [PDF](https://sebh.github.io/publications/egsr2020.pdf)
- **Multiple Importance Sampling:** Veach, E., & Guibas, L. J. (1995). *Optimally Combining Sampling Techniques for Monte Carlo Rendering*. [PDF](https://www.cs.jhu.edu/~misha/ReadingSeminar/Papers/Veach95.pdf)
- **Schlick Approximation:** Schlick, C. (1994). *An Inexpensive BRDF Model for Physically-Based Rendering*. *Computer Graphics Forum*. [PDF](https://wiki.jmonkeyengine.org/docs/3.8/tutorials/_attachments/Schlick94.pdf)
- **Diffuse BRDF:** Burley, B. (2012). *Physically-Based Shading at Disney*. SIGGRAPH Course Notes. [PDF](https://media.disneyanimation.com/uploads/production/publication_asset/48/asset/s2012_pbs_disney_brdf_notes_v3.pdf)
- **VNDF Sampling:** Heitz, E. (2018). *Sampling the GGX Distribution of Visible Normals*. Journal of Computer Graphics Techniques (JCGT), 7(4), 1–13. [PDF](https://www.jcgt.org/published/0007/04/01/paper.pdf)

## License

This project is licensed under the [Apache License 2.0](LICENSE).
