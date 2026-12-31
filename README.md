# Comparing Content Association Techniques Across Spatial Scales in Smartphone–HMD Hybrid AR Interfaces

Source code of the study system for the paper of the same name.

<!-- TODO before release: add authors, venue, DOI and a BibTeX entry. -->

The system is a hybrid user interface that combines an augmented reality head-mounted
display (HMD) with a smartphone: 3D objects are shown in AR, and their textual descriptions
(labels) are shown on the smartphone. Distributing related content across the two displays
requires users to identify and access corresponding information across views, which the
paper refers to as *content association*. The system implements four content association
techniques and two spatial scales.

## Content association techniques

| Technique    | Description |
|--------------|-------------|
| Proximity    | Bringing the smartphone within a threshold distance of an object automatically opens its full description; moving away returns to the overview. No visual linking cue is shown. |
| Line         | Selecting a label or an object displays a connector line from the smartphone to the corresponding object. |
| Color-coding | Each object–label pair is assigned a unique color: the object has a persistent outline in that color, with a matching strip on its smartphone label. |
| Highlight    | Selecting a label or an object outlines the corresponding object. |

With Line, Color-coding and Highlight, AR objects are selected with a phone ray (activated by
pressing and releasing an on-screen button) and labels are selected by tapping them. Either
opens the full description on the smartphone. The interface therefore supports both
directions: *object-to-label* and *label-to-object*. The smartphone interface consists of an
*overview page* listing the labels and a *full description page*.

In the code, the technique is the `StudySettings.Condition` enum (`Proximity`, `Line`,
`Color`, `Highlight`).

## Spatial scale

| Scale       | Description |
|-------------|-------------|
| Table-scale | The AR scene is confined to an area that can be reached by arm movement while the user remains stationary. |
| Room-scale  | The AR scene extends over an area that requires locomotion to reach the distributed objects. |

The spatial layout is the same at both scales: six objects evenly distributed across a 180°
arc in front of the user. The parameters of each scale are defined in
`hmdApp/Assets/1_Scripts/SpatialScale.cs`.

## Repository layout

Three independent Unity projects (Unity **2022.3.60f1**) that are synchronized through
[Photon PUN 2](https://www.photonengine.com/pun):

| Folder        | Runs on            | Role |
|---------------|--------------------|------|
| `hmdApp/`     | HoloLens 2         | Renders the AR objects, the content association techniques and the quiz panel; handles selection; writes the logs. |
| `phoneApp/`   | Android smartphone | Shows the overview page and the full description page; sends touch input to the HMD app. |
| `desktopApp/` | Windows PC         | Experimenter console (sends the block configuration) and OptiTrack bridge (streams the smartphone's pose relative to the HMD). |

Each project keeps its own scripts in `Assets/1_Scripts/`.

In the study, the HMD app ran in the Unity editor on a desktop PC and was streamed to the
HoloLens 2 with Holographic Remoting. It can also be built and deployed to the HoloLens as
a UWP app.

## Requirements

- Unity 2022.3.60f1 with the *Android* build module (phone app) and, only for deploying the HMD app to the device, the *Universal Windows Platform* module
- HoloLens 2; the HMD app uses the Mixed Reality Toolkit 2.8.3 and the Mixed Reality OpenXR plugin (bundled in `hmdApp/Packages/MixedReality/`)
- An Android smartphone (min. API level 22)
- An OptiTrack motion capture system with Motive streaming to the desktop PC, with one rigid body on the smartphone and one on the HoloLens
- A [Photon](https://www.photonengine.com/) account (the free tier is sufficient)
- A Google Cloud API key with the Google Sheets API enabled

## Configuration

**Photon.** In each of the three projects, open
`Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings.asset` and enter your
own *App Id PUN*. All three apps must use the same App Id and the same *Fixed Region*
(for example `eu` or `us`), so that they join the same room.

**Study content (Google Sheets).** Object descriptions and quiz questions are loaded at
run time from two Google Sheets, which must be readable by anyone with the link. Copy
`hmdApp/GoogleSheetsConfig.example.json` to `hmdApp/Assets/Resources/GoogleSheetsConfig.json`
and fill in your API key and the two spreadsheet IDs. This file is ignored by git.

- *Label sheet*, tab `descriptions`: one header row, then one object per row. Column B holds the prefab name (as in `hmdApp/Assets/Resources/SceneObjects/`), column E the description, column G the label title shown on the overview page.
- *Quiz sheet*, tabs `Questions` and `Practice`: one header row, then one question per row. Column C holds the question, columns D-G the four answer options, column H the number (1-4) of the correct option. In `Questions`, each block uses four consecutive rows (block 1 = rows 2-5, block 2 = rows 6-9, ...). The same questions are used at both spatial scales. The training session uses the first eight rows of `Practice`.

**Language.** The study was run in Korean. The descriptions and questions come from the
sheets in whatever language they are written. The few prompts built into the HMD app
(technique name, start button, approach prompt, end-of-quiz message) are English by
default.

**Virtual objects.** The study used 30 fish models from two Unity Asset Store packs (Global
Reef Fish Pack and Fish Pack). They cannot be redistributed, so neither the models nor the
object prefabs built from them are in this repository. To run the HMD app, add your own
object prefabs:

1. Import the models into the HMD project (the two packs, or any other models).
2. For each object, create a prefab in `hmdApp/Assets/Resources/SceneObjects/`. Set the
   prefab and its children to the `Object` layer and add a `MeshCollider` with *Convex*
   ticked to every mesh.
3. Name the prefabs after the entries in `BlockDataManager.cs` (four blocks of six objects
   plus six practice objects), or edit those names to match yours.

**Spatial scale.** In the HMD scene (`hmdApp/Assets/0_Scenes/TestScene.unity`), select the
object with `BlockDataManager` and set **Spatial Scale** to `Table` or `Room`.

**Testing without tracking.** `hmdApp/Assets/1_Scripts/PhoneSimulator.cs` is an editor-only
aid that is not part of the scene: attached to the virtual phone, it moves and rotates it
with the mouse and keyboard, so the HMD app can be tried without OptiTrack.

**Android signing.** The phone project is set up to sign with a custom keystore that is not
part of this repository. Either select your own keystore or untick *Custom Keystore* under
*Project Settings > Player > Publishing Settings*.

**OptiTrack.** In the desktop scene, set the server and local address on the
`OptitrackStreamingClient` and the rigid body IDs of the smartphone and the HoloLens.

## Running a session

1. Start the desktop app (in the Unity editor), the HMD app (in the Unity editor with Holographic Remoting, or on the HoloLens) and the phone app. They join the same Photon room automatically. Start the HMD app while the participant stands at the starting position, looking straight ahead: the AR scene is placed relative to the headset's pose at that moment.
2. In the desktop scene, select the object with `StudyConfigurationManager`, set the participant number, task and block, then tick **Send Config Button**. The technique follows from the participant number and the block (balanced Latin square). Each block uses its own set of six objects and four questions.
3. The start button in the HMD becomes active once the configuration has arrived, the phone is connected, and the labels and questions are loaded. The participant starts the block by selecting the button with the phone ray.
4. Selecting the task `practice` runs the training session, which covers all four techniques and is not logged.

## Logs

The HMD app writes four CSV files per block to `Documents/LogFiles/<participant>/` on the PC
when run in the editor with Holographic Remoting (`Pictures/LogFiles/<participant>/` on the
HoloLens when deployed), named `<participant>_<task>_<technique>_<block>_<log>.csv`:

| File             | Content |
|------------------|---------|
| `SessionLog`     | Start marker and total block duration (ms). |
| `QuizLog`        | Timestamp (ms), question index, selected answer, correct answer, correctness. |
| `InteractionLog` | Timestamp (ms), interaction source, target object index, event (selections, returns to the overview, Proximity activations). |
| `MovementLog`    | HMD position and orientation, logged at 60 Hz. |

## Third-party components

| Component | Location | License |
|-----------|----------|---------|
| Photon PUN 2 (v2.51), Exit Games | `*/Assets/Photon/` | Photon / Unity Asset Store terms |
| Mixed Reality Toolkit 2.8.3 and Mixed Reality OpenXR plugin, Microsoft | `hmdApp/Packages/MixedReality/` | See the license files inside each package |
| OptiTrack Unity Plugin, NaturalPoint | `desktopApp/Assets/optitrack-unity/` | Apache License 2.0 |
| SimpleJSON, Markus Göbel | `hmdApp/Assets/1_Scripts/SimpleJSON.cs` | MIT |
| Noto Sans KR, Google | `*/Assets/*_Fonts/` | SIL Open Font License 1.1 |
| 3D fish models (Unity Asset Store: Global Reef Fish Pack, Fish Pack) | not included; see "Virtual objects" under Configuration | Unity Asset Store terms |

## License

The code written for this project is released under the MIT License (see `LICENSE`).
Third-party components keep their own licenses, listed above.
