# K-Syndicate Architecture Reference

Use this reference when mapping an existing Unity project to the K-Syndicate architecture or explaining where a new behavior belongs.

## Table Of Contents

- Core shape
- Bootstrap and composition roots
- State machine
- Static data
- Runtime services and domain models
- Save/load flow
- UI MVP/MV
- Factories and spawners
- Soft-risk examples

## Core Shape

The architecture is built around explicit ownership:

- One project-level composition root creates long-lived app services and starts the application.
- Each gameplay scene has a scene-level composition root for scene-bound services, UI, spawners, and initializers.
- A state machine owns application flow: bootstrap, load progress, load scene, gameplay, save progress, and feature-specific states.
- Services expose project-facing behavior through interfaces and own runtime state.
- Factories own construction when an object needs runtime data, persisted data, scene objects, or dependency assembly.
- UI follows MVP/MV: views are Unity adapters, presenters own decisions, factories create presenters.
- Static data is loaded once into a static-data access service and queried by services/presenters.
- Save/load is explicit: progress readers/writers copy state between runtime services and save models.

## Bootstrap And Composition Roots

Expected startup chain:

```text
Root project context
-> Project installer/module registrations
-> Project initializer
-> GameStateMachine.Enter(BootstrapState)
-> BootstrapState loads static data
-> LoadProgressState loads or creates progress
-> LoadSceneState loads gameplay scene
-> Gameplay scene context runs scene initializers
-> GameplayState becomes active
```

Project context responsibilities:

- Register the state machine and state factory.
- Register bootstrap states and app-wide infrastructure services.
- Register static-data, persistence, serialization, scene loading, randomness/time, and app-level facades.
- Register the project entry initializer.
- Persist across scene loads when the project requires a global root.

Scene context responsibilities:

- Bind to the project context as parent/root.
- Register scene initializers and scene-bound services.
- Register UI presenter factories, scene spawners, scene-local adapters, and runtime scene object bridges.
- Keep `autoRun` or equivalent enabled if the container framework requires it.

Initializers should be thin. They compose existing services, factories, views, and scene references. They should not hide business rules.

## State Machine

Use a state machine for flow that changes application mode or coordinates multi-step lifecycle:

- Bootstrap and static-data loading.
- Progress loading/default progress creation.
- Scene loading and scene-load callbacks.
- Gameplay entry/exit.
- Save progress and return-to-gameplay flow.
- Feature flows such as tutorial, level loading, combat, menu, pause, reconnect, or results.

Typical state contracts:

```text
IExitableState.Exit()
IState.Enter()
IPayloadedState<TPayload>.Enter(payload)
IUpdateState.Update(deltaTime)
```

The machine should:

- Call `Exit` on the previous state before entering the next state.
- Resolve states through a state factory/composition root, not direct `new` scattered across code.
- Pass explicit payloads for scene loading or feature-specific data.
- Keep scene loading and save/load transitions outside UI views.

Soft recommendation: states can be synchronous or async depending on project conventions. If async is used, route cancellation and errors through the project standard supplied by companion skills.

## Static Data

Static data service responsibilities:

- Load all required configs during bootstrap or a defined loading state.
- Cache configs by stable keys such as enum, id, address/key, or GUID-like id.
- Expose lookup methods that fail clearly when data is missing.
- Keep domain services from loading assets directly.
- Hide the concrete loader behind an asset/resource provider abstraction.

Config rules:

- Use configs as passive data.
- Allow editor validation such as clamping or consistency checks.
- Expose read-only properties.
- Avoid service calls, gameplay methods, subscriptions, instantiation, save mutations, and runtime state.

Soft recommendation: if a project currently uses Resources, do not force a migration. Flag the scalability risk and introduce an abstraction so Addressables or another provider can replace it later.

## Runtime Services And Domain Models

Services own use cases and runtime state:

- Inventory service owns inventory slots, item insertion/removal, unlock rules, weight calculation, and events.
- Wallet/economy service owns money and money-change events.
- Weapon or gameplay services coordinate gameplay actions from project-owned models.
- Save/load service owns save/load orchestration, storage, serialization, and progress reader/writer updates.

Domain/runtime models should be plain C# where practical:

- Prefer project-owned types, value objects, and interfaces.
- Expose read-only views when consumers should not mutate internals.
- Publish domain events for state changes that UI can react to through presenters.
- Avoid direct Unity object dependencies in core rules unless the project explicitly treats Unity types as domain primitives.

Soft recommendation: `Debug`, `Mathf`, `Object.Instantiate`, and scene APIs in domain/services are warning signs. If immediate removal is too disruptive, isolate them behind logging, math, spawning, or scene-loading ports.

## Save/Load Flow

Expected flow:

```text
LoadProgressState
-> SaveLoadService.LoadProgress()
-> Storage.TryLoad()
-> PersistentProgressService.LoadProgress(json) or SetDefaultProgress()
-> SaveLoadService updates registered readers

SaveProgressState or application quit
-> SaveLoadService asks writers to write runtime state
-> Serializer converts ProjectProgress
-> Storage saves data
```

Recommended contracts:

- `IProgressReader.ReadProgress(ProjectProgress progress)`
- `IProgressWriter.WriteProgress(ProjectProgress progress)` extends reader when needed.
- Runtime services do not serialize themselves directly.
- Scene initializers or feature composition roots register/unregister scene-bound readers/writers.
- Project-level readers/writers are registered in the project context.

Risk checks:

- Registering the same reader multiple times can duplicate work or produce inconsistent writes.
- Save data should not reference Unity objects, views, presenters, or SDK types.
- Default progress must initialize every data section that writers assume exists.

## UI MVP/MV

Base shape:

```text
IView
View : MonoBehaviour, IView
IPresenter
Presenter<TView> where TView : IView
IConcreteView : IView
ConcreteView : View, IConcreteView
IConcretePresenter : IPresenter
ConcretePresenter : Presenter<IConcreteView>, IConcretePresenter
IConcretePresenterFactory
ConcretePresenterFactory
```

View responsibilities:

- Store serialized Unity UI references.
- Raise events such as `Clicked`, `ValueChanged`, or `SaveButtonClicked`.
- Render values through methods such as `SetText`, `SetImage`, `SetInteractable`, or `ShowError`.
- Add/remove Unity listeners in `OnActivate`/`OnDeactivate`.

Presenter responsibilities:

- Subscribe/unsubscribe to view and service events in `Activate`/`Deactivate`.
- Convert service/domain state into view calls.
- Call application services or enter states.
- Never depend on a concrete MonoBehaviour view class.

Initializer responsibilities:

- Hold scene references to concrete views and containers.
- Request presenters from factories.
- Activate presenters.
- Deactivate presenters on scene disable/destroy.

## Factories And Spawners

Use factories when creation requires dependencies, runtime input, loaded progress, scene references, or interface return types.

Use spawners when creation requires Unity object instantiation:

- Prefab lookup belongs in static data or an asset provider.
- Instantiation belongs in a spawner/factory layer.
- Presenter creation belongs in presenter factories.
- Presenters should not instantiate views directly unless the project has intentionally merged presenter factory and spawner roles.

Factory risk examples:

- Direct `new Presenter(...)` inside random MonoBehaviours increases coupling.
- Direct `Object.Instantiate` inside presenters mixes UI decisions with Unity object creation.
- Service factories are useful for persisted construction, but unnecessary factories can add indirection when direct DI registration is enough.

## Soft-Risk Examples

Flag these as risks and propose the smallest fix:

- Duplicate DI registrations for the same service/interface in one context.
- UI calling save/load, scene loading, SDK calls, or gameplay mutations directly from a button.
- Configs holding behavior or mutable runtime state.
- Domain models using Unity logging, scene APIs, or object APIs.
- Initializers containing business rules instead of composition.
- State transitions hidden in views or unrelated MonoBehaviours.
- Save data referencing runtime services, views, presenters, Unity objects, or SDK types.
- Missing unsubscribe paths for view, service, application, or Unity events.
- Feature code added without checking project and scene contexts.
