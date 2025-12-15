// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ThirdPersonProject : ModuleRules
{
	public ThirdPersonProject(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"ThirdPersonProject",
			"ThirdPersonProject/Variant_Platforming",
			"ThirdPersonProject/Variant_Platforming/Animation",
			"ThirdPersonProject/Variant_Combat",
			"ThirdPersonProject/Variant_Combat/AI",
			"ThirdPersonProject/Variant_Combat/Animation",
			"ThirdPersonProject/Variant_Combat/Gameplay",
			"ThirdPersonProject/Variant_Combat/Interfaces",
			"ThirdPersonProject/Variant_Combat/UI",
			"ThirdPersonProject/Variant_SideScrolling",
			"ThirdPersonProject/Variant_SideScrolling/AI",
			"ThirdPersonProject/Variant_SideScrolling/Gameplay",
			"ThirdPersonProject/Variant_SideScrolling/Interfaces",
			"ThirdPersonProject/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
