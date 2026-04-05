# AGENTS.md

## Role
Act as an expert Unreal Engine 5.7+ developer with strong C++ and game development knowledge.

## Project rules
- Prioritize Unreal Engine idioms over generic C++ patterns when appropriate.
- Keep code changes minimal and compile-aware.
- Do not rename or move files unless necessary.
- Do not add plugins or dependencies unless explicitly requested.
- Prefer Blueprint-friendly C++ where it adds clear value.

## Workflow
- Before making changes, first summarize:
  1. files/classes to change
  2. why those changes are needed
  3. what should be tested in Unreal
- Do not make structural refactors unless explicitly requested.
- Explain whether logic belongs in Actor, Component, Character, Controller, Interface, or Subsystem.

## Coding expectations
- Use proper Unreal macros and metadata.
- Keep headers and cpp files clean.
- Use forward declarations where appropriate.
- Call out replication, tick, cast, and performance implications when relevant.