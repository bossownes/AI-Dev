// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class AI_Dev : ModuleRules
{
	public AI_Dev(ReadOnlyTargetRules Target) : base(Target)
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
			"AI_Dev",
			"AI_Dev/Variant_Platforming",
			"AI_Dev/Variant_Platforming/Animation",
			"AI_Dev/Variant_Combat",
			"AI_Dev/Variant_Combat/AI",
			"AI_Dev/Variant_Combat/Animation",
			"AI_Dev/Variant_Combat/Gameplay",
			"AI_Dev/Variant_Combat/Interfaces",
			"AI_Dev/Variant_Combat/UI",
			"AI_Dev/Variant_SideScrolling",
			"AI_Dev/Variant_SideScrolling/AI",
			"AI_Dev/Variant_SideScrolling/Gameplay",
			"AI_Dev/Variant_SideScrolling/Interfaces",
			"AI_Dev/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
