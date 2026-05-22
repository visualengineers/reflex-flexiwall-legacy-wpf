# FlexiWallWPF (Legacy)

WPF Application for experimenting with layer-based interaction on Elastic Displays.

![Application](doc/flexiwallwpf_screen.png)

## Prerequisites

* .NET Framework 4.8.1 [Download][download-uri]
* for using Kinect for Windows: 
  * Kinect for Windows SDK v1.8 [Download][download-uri-kinect]
  * Copy `Microsoft.Kinect.dll` and `Microsoft.Kinect.xml` to directory `lib\Kinect_1_8`

## Application

* Run the project `FlexiWallWPF` (JetBrains Rider or Visual Studio recommended)
* without any connected sensors, it is possible to use the mouse-based emulator layer:
  * Click and drag size of the deformation
  * move the cricle by holding the middle mouse button
  * circles can be selected by hovering or in the list in the side panel
  
## Keyboard Shortcuts

| Shortcut               | Description                                                                                       |
|------------------------|---------------------------------------------------------------------------------------------------|
| `F1`                   | Toggle Help Panel                                                                                 |
| `F2`                   | Toggle Log Window                                                                                 |
| `F10`                  | Toggle Properties Panel                                                                           |
| `F11`                  | Minimize Main Window                                                                              |
| `F12`                  | Toggle Fullscreen                                                                                 |
| `Esc`                  | Close the application                                                                             |

## custom data sets

* the application supports exactly 7 layers
* the layers consist of plain jpg or png files as textures 
* place the textures inside the Resources folder of the project `FlexiWallWPF`
* edit the file `data.xml` in the same directory (see example data for correct format)

[download-uri]: https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481
[download-uri-kinect]: https://www.microsoft.com/en-us/download/details.aspx?id=40278