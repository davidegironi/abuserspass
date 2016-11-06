
#solution name to build
$solutionName = "ABUsersPass"

#set version
$versionMajor = "1"
$versionMinor = "1"
$versionBuild = GetVersionBuild
$versionRevision = "7"
#build version number
$assemblyVersion = GetVersion $versionMajor $versionMinor $versionBuild $versionRevision
$fileVersion = $assemblyVersion

#base folder for of the solution
$baseDir  = Resolve-Path .\..\

#release folder for of the solution
$releaseDir = Resolve-Path .\..\..\Release

#builder parameters
$buildDebugAndRelease = $false
$treatWarningsAsErrors = $true
$releaseDebugFiles = $false

#remove elder release builds for the actual version
$removeElderReleaseWithSameVersion = $true

#folders and files to exclude from the packaged release Source
$releaseSrcExcludeFolders = @('"_DevTools"', '".git"');
$releaseSrcExcludeFiles = @('".git*"');

#builds array
#include here all the solutions file to build	
$builds = @(
	@{
		#solutions filename (.sln)
		Name = "ABUsersPass";
		#msbuild optionals contants
		Constants = "";
		#projects to exclude from the release binary package
		ReleaseBinExcludeProjects = @(
			@{
				Name = "ABUsersPassModel.Test";
			},
			@{
				Name = "ABUsersPassModel.TestConsole";
			},
			@{
				Name = "ABUserLoginPass.Test";
			},
			@{
				Name = "ABUserLoginPass.TestConsole";
			},
			@{
				Name = "ABUserLoginPass.Debug";
			},
			@{
				Name = "ABUserLoginPassAPI.Debug";
			}
		);
		#files to include in the release binary package
		ReleaseBinIncludeFiles = @();
		#unit tests to run
		Tests = @(
			@{
				Name = "ABUsersPassModel.Test";
				TestDll = "ABUsersPassModel.Test.dll"
			},
			@{
				Name = "ABUserLoginPass.Test";
				TestDll = "ABUserLoginPass.Test.dll"
			}

		);
		#commands to run before packaging of the release source
		ReleaseSrcCmd = @(
			@{
				Cmd = ".\dbsql-backuptsql.bat Src"
			},
			@{
				Cmd = ".\dbsql-backupsqlschema.bat Src"
			}
		);
		#commands to run before packaging of the release source
		ReleaseBinCmd = @(
			@{
				Cmd = ".\copylicense.bat"
			},
			@{
				Cmd = ".\dbsql-backuptsql.bat Bin"
			},
			@{
				Cmd = ".\dbsql-backupsqlschema.bat Bin"
			}
		);
	};
)