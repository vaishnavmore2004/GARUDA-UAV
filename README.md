Overview
GARUDA UAV is a Unity-based research and educational prototype that combines interactive drone flight simulation, an onboard camera preview, autonomous virtual characters, a local Python computer vision service, flight telemetry, and session dataset generation in a unified operator dashboard.

The project demonstrates communication between a C# simulation frontend and a Python REST API. Its current vision module detects faces in controlled static test images and returns bounding-box coordinates. Virtual avatar profiles are manually registered and retrieved from Unity metadata, independently of computer vision.

Scope: This is a virtual simulation, not a deployed surveillance system or physical UAV controller. Continuous camera-based face detection and biometric identity recognition are not implemented.
Table of contents
- Implemented features
- System architecture
- Technology stack
- Repository structure
- Prerequisites
- Installation and execution
- Keyboard controls
- API reference
- Dataset generation
- Troubleshooting
- Team handover and roadmap
- Contributing
- Assets and licensing
Implemented features
Module	Current implementation
UAV simulation	Manual translation, yaw, altitude control, hover and speed boost
Camera system	Third-person view, onboard view, Render Texture preview, camera adjustment
Virtual environment	3D terrain and animated virtual human characters with autonomous roaming
Python backend	Local FastAPI service, health and system endpoints, image upload endpoint
Computer vision	OpenCV Haar Cascade face detection on controlled static images
Unity–Python bridge	HTTP requests, multipart PNG uploads and JSON response parsing
Detection visualization	Bounding boxes and generic face labels over the submitted test image
Avatar database	Manually registered virtual avatar IDs and descriptive metadata
Dashboard	Flight telemetry, backend status, vision test results, avatar panel and recording status
Session recorder	Timestamped simulated flight measurements and selected events exported to CSV


System architecture
```mermaid
flowchart LR
    subgraph Unity[Unity simulation]
        D[DroneController] --> HUD[Integrated dashboard]
        CAM[DroneCameraController] --> LIVE[Live camera preview]
        LIVE --> HUD
        H[HumanMovement] --> V[Virtual environment]
        ID[CharacterIdentity] --> A[AvatarInformationDisplay]
        A --> HUD
        T[Static synthetic test image] --> C[GarudaAPIClient]
        C --> HUD
        C --> BOX[BoundingBoxRenderer]
        BOX --> TEST[Static analysis panel]
        D --> LOG[GarudaEventLogger]
        C --> LOG
        A --> LOG
        LOG --> CSV[Telemetry.csv and Events.csv]
    end
    subgraph Python[Local Python backend]
        API[FastAPI] --> CV[OpenCV VisionEngine]
        CV --> API
    end
    C -->|HTTP GET health / POST detect| API
    API -->|JSON response| C
```
The live camera preview and the static vision test are separate paths. The avatar profile is retrieved from explicitly assigned scene metadata; the detector does not produce a person's name or identity.
Technology stack
Technology	Purpose
Unity	3D simulation, rendering, scene management
C#	Flight controls, UI, networking, logging
TextMeshPro	Dashboard text
Render Texture	Onboard camera preview
Python 3.13	Backend runtime used during development
FastAPI / Uvicorn	Local REST service
OpenCV 4.12.0.88	Image processing and Haar Cascade detector (pip package version)
NumPy	Image array processing
python-multipart	Multipart image uploads
Mixamo	Character animation workflow
Git / Git LFS	Source control and binary asset management
JSON / CSV	API responses and exported simulation records


Repository structure
GARUDA-UAV/
├── Assets/                    # Unity scenes, scripts, models, textures and UI
├── Packages/                  # Unity package manifest and lock file
├── ProjectSettings/           # Unity configuration and editor version
├── PythonBackend/
│   ├── main.py                # FastAPI endpoints
│   ├── vision_engine.py       # OpenCV detector
│   └── requirements.txt       # Python dependencies
├── .gitattributes             # Git LFS tracking rules
├── .gitignore                 # Generated files excluded from version control
└── README.md
Unity script files may be located directly under Assets/ or in subfolders. Use the Project search to locate them rather than moving them unnecessarily. Preserve all Unity .meta files.
Key scripts
Script	Responsibility
DroneController.cs	Drone movement and telemetry
DroneCameraController.cs	Camera switching and adjustments
HumanMovement.cs	Virtual character roaming
GarudaAPIClient.cs	Health checks and static image upload
BoundingBoxRenderer.cs	Detection overlays on test imagery
CharacterIdentity.cs	Virtual avatar metadata
AvatarInformationDisplay.cs	Manual profile loading and clearing
GarudaDashboardController.cs	Telemetry and system status updates
GarudaEventLogger.cs	Session records and CSV export


Prerequisites
- Windows desktop (development environment used for this prototype).
- Unity Hub and the Unity Editor version specified in ProjectSettings/ProjectVersion.txt.
- Python 3.13 with pip (the tested development runtime).
- Git and Git LFS.
- An IDE such as Visual Studio or Visual Studio Code.
The exact Unity Editor version is recorded by the project itself; use that version to avoid an unnecessary upgrade. No standalone Windows executable is required.
Installation and execution
1. Clone the repository
Open PowerShell and run the following. Replace the URL placeholder with the actual GitHub repository URL.
git lfs install
git clone https://github.com/YOUR_USERNAME/GARUDA-UAV.git
cd GARUDA-UAV
git lfs pull
2. Install Python dependencies
From the repository root:
cd PythonBackend
python --version
python -m pip install -r requirements.txt
A virtual environment is optional; the prototype was developed without one. If using a shared Python installation, a virtual environment is preferable to avoid package conflicts.

The expected dependency list is:
fastapi
uvicorn
opencv-python==4.12.0.88
numpy
python-multipart
Keep the OpenCV pin: the development environment previously encountered a missing CascadeClassifier attribute with OpenCV 5.1.0.

Verify the detector dependency:
python -c "import cv2; print(cv2.__version__); print(cv2.CascadeClassifier)"
3. Start the backend
From PythonBackend/:
python -m uvicorn main:app --host 127.0.0.1 --port 8000 --reload
Keep the terminal running. Open these local URLs:
- Health check: http://127.0.0.1:8000/health
- Interactive API documentation: http://127.0.0.1:8000/docs
A successful health request should return HTTP 200. The service is intended to remain bound to localhost.
4. Open the Unity project
1. Open Unity Hub and select Add → Add project from disk (wording may vary by version).
2. Select the cloned repository root containing Assets, Packages and ProjectSettings.
3. Open the project using its recorded Editor version and allow assets to import.
4. Open the main GARUDA scene (expected name GARUDA_Main; use Project search if it is in a different folder).
5. Ensure the Python server is running and press Play.
6. Click inside the Game window. Verify BACKEND: CONNECTED and test flight controls.
5. Verify the computer vision test
Press T to submit the assigned static test texture. The Unity Console should print a JSON response, and the Python terminal should show POST /detect with HTTP 200. A zero face count is a valid response, not necessarily a networking failure.

The temporary DetectionPanel is disabled in the normal dashboard layout. To inspect bounding boxes, enable the panel in the Hierarchy and repeat the test. Use a controlled fictional/synthetic test portrait that is permitted for redistribution; assign the same readable texture to the API client and analysis Raw Image.
6. Inspector reference checks (if needed)
Scene references should survive cloning when .meta files are preserved. If a reference is missing, check the following assignments:
Component / field	Expected scene object
Dashboard / Drone Controller	DroneSystem
Dashboard / API Client	DroneSystem/Drone
Dashboard / Telemetry Text	FlightTelemetryPanel/TelemetryText
Dashboard / System Status Text	HeaderPanel/SystemStatusText
API Client / Test Image	VisionTestImage (readable Texture2D)
API Client / AI Status Text	AIStatusText under AIStatusPanel
Bounding Box Renderer / API Client	DroneSystem/Drone
Bounding Box Renderer / Container	DetectionImage/BoundingBoxContainer
Avatar display / Selected Avatar	Registered virtual avatar with CharacterIdentity
Avatar display / Avatar Info Text	AvatarInfoPanel/AvatarInfoText
Logger / Drone Controller	DroneSystem
Logger / API Client	DroneSystem/Drone
Logger / Avatar Display	AvatarInfoPanel
Logger / Logging Status Text	LoggingPanel/LoggingStatusText


Keyboard controls
Input	Action
W / A / S / D	Horizontal movement
Q / E	Yaw rotation
R / F	Increase / decrease altitude
Space	Hover
Shift	Speed boost
C	Switch camera mode
Right mouse drag	Adjust onboard camera angle
Mouse scroll	Camera zoom
V	Reset onboard camera
B	Check backend connectivity
T	Submit static vision test image
I	Load manually assigned virtual avatar profile
K	Clear avatar profile
L	Start / stop session recording


API reference
Base URL: http://127.0.0.1:8000
Method	Endpoint	Purpose
GET	/	Backend entry point
GET	/health	Health check
GET	/system	System information
POST	/detect	Process a controlled uploaded image
GET	/docs	Swagger interactive documentation


The /detect endpoint accepts multipart/form-data with a file field named file. The current implementation limits uploads to 5 MB. To test from PowerShell, replace the example path with a permitted synthetic portrait:
curl.exe -X POST "http://127.0.0.1:8000/detect" -F "file=@synthetic_test.png"
Example response from a previous development test:
{
  "status": "success",
  "face_count": 1,
  "image_width": 2048,
  "image_height": 1024,
  "processing_time_ms": 629.59,
  "detections": [
    {"label": "Face", "x": 839, "y": 62, "width": 344, "height": 344}
  ]
}
Coordinates refer to the submitted image in pixels, with the origin at its top-left. Latency is backend image-processing time, not end-to-end latency. The example is one observation, not a performance guarantee or accuracy measurement.
Dataset generation
The recorder starts automatically in the current configuration and can be toggled using L. It creates a timestamped session folder under:
Application.persistentDataPath/GARUDA_Logs/<session_id>/
├── Telemetry.csv
└── Events.csv
On Windows, Application.persistentDataPath typically resolves under %USERPROFILE%\AppData\LocalLow\<CompanyName>\<ProductName>. Copy the exact output directory from the Unity Console message GARUDA recording saved:.
Telemetry.csv
Timestamp,Altitude_m,Speed_mps,Heading_deg
2026-11-29T21:00:01.0000000+05:30,5.00,0.00,0.00
2026-11-29T21:00:02.0000000+05:30,5.80,3.20,15.00
The above rows are illustrative. Actual telemetry is sampled at the configured interval (default one second).
Events.csv
Timestamp,Event_Type,Details
2026-11-29T21:00:00.0000000+05:30,"SESSION_START","GARUDA simulation started"
2026-11-29T21:00:03.0000000+05:30,"BACKEND_STATUS","Connected"
2026-11-29T21:00:08.0000000+05:30,"STATIC_VISION_RESULT","Faces=1; Latency_ms=629.59"
Recorded event categories include session start/end, backend status changes, API request starts, static vision results and manually selected/cleared virtual avatar IDs. The current implementation logs response changes, so identical consecutive responses may not produce distinct result events. It does not capture all Unity warnings and errors.

These exports are simulation telemetry and event logs, not a face-recognition training dataset. Share only reviewed, non-sensitive sample logs in the public repository.
Troubleshooting
Issue	Resolution
Missing cv2.CascadeClassifier	Verify the correct interpreter and install the pinned OpenCV package. Avoid installing multiple OpenCV variants together.
Backend offline	Start Uvicorn, verify /health, then press B in Unity.
/favicon.ico returns 404	Harmless browser icon request; check /health instead.
Port 8000 already in use	Stop the duplicate server or coordinate a port change in the client and backend.
HTTP connection blocked	Check Unity Player HTTP settings for local development. Keep the API on localhost.
HTTP 422	Ensure the multipart field is named file.
HTTP 413	Use a smaller permitted test image.
Texture is not readable	Select the texture and enable Read/Write, set Compression to None, then Apply.
Face count is zero	The API may be working; use a suitable controlled frontal synthetic test image.
Bounding boxes missing	Enable DetectionPanel, assign its references and repeat T.
Boxes misplaced	Ensure the overlay container stretches across the same displayed texture with zero offsets and unit scale.
Missing models after clone	Run git lfs pull; check asset permissions and missing .meta files.
Controls do not respond	Focus the Game window; verify Active Input Handling supports the existing input API.
UI overlaps	Use a 16:9 Game view, 1920 × 1080 Canvas reference resolution, correct anchors and unit scale.


Team handover and roadmap
Current limitations
- Static image computer vision is independent of the live camera preview.
- Avatar profiles are manually loaded from Unity metadata, not inferred from images.
- Haar Cascade can miss rendered faces or produce false positives.
- Backend connection status is refreshed by requests; it is not continuous health monitoring.
- Optional FPS monitoring and performance optimization were deferred.
- No physical UAV integration, biometric identity recognition, or standalone executable is included in the current scope.
- Fresh-clone verification on another teammate's machine remains to be completed.
Recommended next tasks
Priority	Task	Suggested acceptance criterion
P0	Clean clone and dependency validation	Teammate opens the main scene and connects to the backend without missing references.
P0	Asset and licensing audit	Every publicly distributed model, animation, image and package has documented redistribution permission.
P1	Automated backend tests	Health, valid image, invalid image and oversized upload tests pass.
P1	Vision benchmark	Report repeated latency and detection results on a documented set of fictional synthetic test images, including negative examples.
P1	Logging reliability	Every completed test request has a distinct event ID; errors and timestamps are handled consistently.
P1	UI refinement	Dashboard remains readable at supported desktop resolutions.
P2	Expand fictional simulation scenarios	Add original or licensed virtual characters, terrain and non-identifying scene objects.
P2	Simulation camera integration	Evaluate non-identifying scene analysis on controlled synthetic scenes, separate from avatar metadata.
P2	Reproducibility	Document exact dependency versions, test procedure and known limitations.
P3	Packaging (optional)	Decide whether a standalone build is needed after source integration is stable.


Contributing
1. Clone the repository and create a feature branch, for example git switch -c feature/dashboard-refinement.
2. Keep Unity asset serialization set to Force Text and preserve .meta files.
3. Avoid committing generated Unity folders (Library, Temp, Logs, obj, UserSettings), Python caches, credentials, or local environment files.
4. Keep large binary assets under the repository's Git LFS rules.
5. Test both Unity and Python functionality before committing changes.
6. Open a pull request describing the change, test results and known limitations. Coordinate scene edits to minimize Unity YAML merge conflicts.
Assets and licensing
Public visibility does not grant permission to redistribute third-party assets. Before pushing, verify the terms for downloaded models, animations (including Mixamo), portraits, textures, and Unity Asset Store content. Exclude assets that cannot be redistributed and provide permitted substitutes or documented acquisition instructions. Never publish confidential material, credentials, or personal data.

No project-wide open-source license has been selected yet. The maintainers should agree on licensing for original code and document third-party asset terms separately before granting reuse rights.
Contributors
GARUDA UAV development team. Contributors can add their names, roles and GitHub profiles here once confirmed.
Project status: Working development prototype, prepared for continued team development. The repository is intended to contain source files rather than a packaged application.

### UAV Camera Snapshot System

- Press `P` to capture the onboard camera frame.
- Automatically saves snapshots in PNG format.
- Generates unique timestamp-based filenames.
- Stores images in Unity's persistent data directory
  under `GARUDA_Captures`.
- Displays the saved image path in the Unity Console.
- Supports capture in third-person camera preview mode.
- No additional dependencies or UI panels required.
