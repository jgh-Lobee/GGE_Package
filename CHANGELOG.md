# Change Log

## [0.1.1] - 2026-12-05

### Added
- Confirmation dialog before generating more than 5000 GameObjects (skipped in batch mode).
- Validation of `.gridmap` input before generating prefabs:
    - Cell coordinates must be within +- 1 million, and cells must be [x, y] pairs.
    - Footprint must be [width, height], each between 1 ~ 256.
    - Layer ids must not be empty or contains '/'.
    - Cell size must be greater than 0.

### Changes
- Error messages now include the layer id, and the asset GUID when an asset is not found.
- Importer inspector shows the cell count in English.

### Fixed
- Export catalog no longer deletes files through a linked (junction / symlink) `thumbs` folder. Only the link itself is removed, and otherwise only top-level `.png` files are cleared.

## [0.1.0] - 2026-12-04

### Added
- **Tools/GridMap/Catalog** : writes `GridMapCache/catalog.json` and thumbnails for the project's sprites and prefabs, identified by GUID (and localId for sprites in a sheet).
- `.gridmap` importer with an inspector and a **Generate Prefabs** button.
- Generates `*_Generated/*_Tiles.prefab` (one Tilemap per tile layer, Sorting Order from the layer order) and `*_Objects.prefab` (prefab instances per object layer).
- **Tools/GridMap/Auto Generate** option to regenerate on reimport (off by default).

[0.1.1]: https://github.com/jgh-Lobee/GGE_Package/releases/tag/v0.1.1
[0.1.0]: https://github.com/jgh-Lobee/GGE_Package/releases/tag/v0.1.0