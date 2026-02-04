HazelRootDirectory = os.getenv("HAZEL_DIR")

include (path.join(HazelRootDirectory, "Hazel", "vendor", "Coral", "Premake", "CSExtensions.lua"))

workspace "BallsAdventure"
	targetdir "build"
	startproject "BallsAdventure"
	configurations { "Debug", "Release", "Dist" }

group "Hazel"

include (path.join(HazelRootDirectory, "Hazel", "vendor", "Coral", "Coral.Managed"))
include (path.join(HazelRootDirectory, "Hazel-ScriptCore"))

group ""

project "BallsAdventure"
	location "Assets/Scripts"
	kind "SharedLib"
	language "C#"
	dotnetframework "net8.0"

	targetname "BallsAdventure"
	targetdir "Assets/Scripts/Binaries"
	objdir "Assets/Scripts/Intermediates"

    propertytags {
        { "AppendTargetFrameworkToOutputPath", "false" },
        { "Nullable", "enable" },
    }

	files {
		"Assets/Scripts/Source/**.cs", 
	}

    links {
        "Hazel-ScriptCore"
    }

	filter "configurations:Debug"
		optimize "Off"
		symbols "Default"

	filter "configurations:Release"
		optimize "On"
		symbols "Default"

	filter "configurations:Dist"
		optimize "Full"
		symbols "Off"
