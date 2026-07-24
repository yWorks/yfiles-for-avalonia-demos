
# yFiles for Avalonia Programming Samples Overview
The [yFiles for Avalonia](https://www.yfiles.com/the-yfiles-sdk/dotnet/yfiles-for-avalonia) programming samples are extensive Visual Studio projects with **full C# source code** that present the functionality of the yFiles for Avalonia diagramming library. All programming samples can be found in subdirectories of the current directory. Most samples are self-contained, i.e., they consist of a single Visual Studio project. 


## Working with the samples
All demos can be accessed by opening the solution file (yFiles Demos.sln) in this folder. 




### Upgrade instructions
If you currently have an active yFiles for Avalonia subscription and license, and want to try out new (or old) demos, you have to place your existing license file in the `lib/` folder where it will be picked up when building demos in this package. 
### Required SDKs
The demos in this folder are targeted to .NET 9.0. You can change the framework in the project’s properties or the csproj file itself. The minimum required framework version is .NET 8.0. 

In contrast to the Visual Studio installer, JetBrains Rider may not install the required .NET SDK versions. To run the demos seamlessly in Rider, an installation of .NET Core / .NET may be needed. 


### Troubleshooting

#### To run this application, you must install .NET / Target framework not installed
The demos target a .NET SDK which is not installed on your development machine. 



Either install an SDK which supports the required target framework or update the target framework to a version which is already installed on your machine. 
#### NETSDK1005: Asset file is missing target
.NET 5.0 and higher require MSBuild 16.8 or higher. Most likely you are working with an older version of JetBrains Rider which uses its own MSBuild. 

Set the MSBuild version (Build,Execution,Deployment > Toolset and Build) to 16.8 or higher. An appropriate MSBuild.dll should be provided in the .NET SDK and automatically be detected by Rider. 


#### Security Warning when Opening a Demo or Tutorial Project in Visual Studio
Visual Studio might show a Security Warning when opening the demo or tutorial solution. This happens because the solution and project files were contained in a zip archive which was downloaded from the web. 

It is safe to open the projects, anyway. 


#### Untrusted Solution yFiles Demos in JetBrains Rider
In JetBrains Rider, each solution you open is untrusted by default. Therefore, you see this dialog which lets you choose to trust the solution or not. You can find more details [in the JetBrains Rider help](https://www.jetbrains.com/help/rider/Creating_and_Opening_Projects_and_Solutions.html#trusted-and-untrusted-solutions) 

The yFiles for Avalonia demo project files contain a `PropertyGroup` that attempts to automatically detect the installed .NET SDK. This poses no security risk. 

Click the **Trust and Open** button to open the solution. 


#### File Path too Long when Building for Android
Since a build for Android involves building for Java, there will be long path names. Especially in combination with our long folder name, this most likely will cause problems. In most cases it is sufficient to rename the yFiles folder, for example to `yFiles`. 

Another option is to disable the MAX_PATH limit. On Windows 11, this can be done conveniently in the system settings: <ol> * Open Settings (Win + I)
* Navigate to System > Advanced
* Toggle "Enable long paths" to On
</ol> 


#### The recent changes are missing in the library
When yFiles is included as NuGet package, NuGet might prefer to get the package from the cache instead of the newer one. This might happen during an extension to the initial evaluation phase since the evaluation libraries have the same version number. 

Remove the yFiles packages from the local NuGet cache. Typically, the cache is located at `C:\Users\USER\.nuget\packages`. If not, you can get the cache folder by running 

dotnet nuget locals global-packages --list```
Either way, delete the folder `yfiles.yfilesforavalonia.complete` from there. 


### Running a Single Sample
To open a specific programming sample, the corresponding Visual Studio project file (usually named `[demoname].csproj`) can be found in the demo's directory, which also uses the `[demoname]` naming scheme. <br /> Note that samples that demonstrate related aspects are grouped together in solution folders. 

<a id="samples"></a> 
### Programming Samples Categories

| Category | Folder | Description |
|:---|:---|:---|
|[Demo Browser](DemoBrowser) |**DemoBrowser** | A collection of demos which show the different features of yFiles. |




#### See also
[Product Page](https://www.yfiles.com/the-yfiles-sdk/dotnet/yfiles-for-avalonia)  
[API Documentation](https://docs.yworks.com/yfileswpf)    
[Help and Support](https://www.yworks.com/products/yfiles/support)


#### Contact
yWorks GmbH  
Vor dem Kreuzberg 28  
72070 Tuebingen  
Germany  
Phone: +49 7071 979050
Email: contact@yworks.com

COPYRIGHT &#x00A9; 2026 yWorks   


