# Порт EXILED (форк FLX) на SCP:SL 15.0

Игра: public-beta build 27216658 (`15.0.0-public-beta-early-750ba439`). Ветка `scpsl-15.0`, сборка `_tools/build15.sh` против `References15`.

## Решения порта

### Сборки и пространства имён
- `ItemType`/`ItemCategory` теперь `InventorySystem.Items.*` — в файлы добавлен `using InventorySystem.Items;`.
- `ItemIdentifier`, `ItemSerialGenerator`, `IIdentifierProvider` — `InventorySystem.Items.Identifiers`; `LastHumanTracker` — `PlayerRoles.PlayableScps.Trackers`.
- `Discord.LogLevel` (параметр `Log.Send`) уехал в `DiscordGameSDK.dll` — в `Exiled.API.csproj` добавлена ссылка, сигнатура `Log.Send` прежняя.
- Устаревшие API Unity 6 (TreatWarningsAsErrors): `FindFirstObjectByType` -> `FindAnyObjectByType` (объекты-одиночки, порядок не важен);
  `FindObjectsByType(..., FindObjectsSortMode.None)` -> `FindObjectsByType(FindObjectsInactive)`;
  `GetInstanceID()` -> `GetEntityId().GetHashCode()` (`EntityId.GetHashCode` возвращает то же int, что и `GetInstanceID`).

### Exiled.API
- Структуры (`Locker`, `Generator`, `Workstation`): `StructurePositionSync` удалён в 15.0. Позицию и поворот клиенту теперь передаёт
  spawn-сообщение Mirror при респавне (так же делает LabAPI 15.0 `Structure.Position/Rotation`). Сеттеры `Position/Rotation`
  меняют `transform` и вызывают `IStructureSync.Respawn()` как раньше; запись в `Network_position/_rotationY` убрана.
  `PrefabHelper.Spawn` — блок со `StructurePositionSync` убран (`Instantiate` уже ставит позицию/поворот).
- `Window`: `BreakableWindow` -> `MapGeneration.Spawnables.BreakableGlass` (тот же функционал: `Health`, `IsBroken`, `LastAttacker`,
  `_preventScpDamage`, `ServerDamageWindow`). Устаревший (`Obsolete(error)`) `SyncStatus` теперь читает/пишет `IsBroken` (поля `_prevStatus` нет).
- `Player.Reconnect`: `RoundRestartType.FullRestart` больше нет; переподключение к этому же серверу в 15.0 — `ServerRebootRestart`
  (клиент отключается и переподключается через `delay`), редирект — `RedirectRestart`. `reconnect: false` раньше означал «отключить без
  переподключения» — теперь это `Connection.Disconnect()` (флага Reconnect в сообщении 15.0 нет).
- `Server.RestartRedirect/ShutdownRedirect`: `new RoundRestartMessage(port, 0)` — конструктор редиректа 15.0, поведение то же.
- `Round.Restart`: `RoundRestart.InitiateRoundRestart` + `CustomNetworkManager.EnableFastRestart` -> `RoundRestart.ServerRestartRound()`.
  В 15.0 один режим рестарта раунда (игроки остаются, как при fast restart), параметр `fastRestart` ни на что не влияет.
- `ExplosionDamageHandler` получил параметр жертвы (броня берётся у жертвы, а не у атакующего): в `Player.Hurt(attacker, ...)` и
  `GenericDamageHandler(DamageType.Explosion)` передаётся footprint цели.
- `Generator`: `HasFlag` стал статическим в `GeneratorBase`; `_lastActivator` -> свойство `LastActivator`.
- `Lift`: `_animationTime` -> `_travelTime` (то же время поездки, сравнивается с `TargetLagCompensation`); `RotationTime` — `_rotationTime`
  у `StandardElevatorChamber` (у других видов лифта 15.0 поворота нет -> 0). `Bounds`: явного приведения `RelativeBounds -> Bounds` больше нет,
  оставлено то же значение, что давало старое приведение: `new Bounds(Origin, Extents)`.
- `Map.DecontaminationState/RemainingDecontaminationTime/IsDecontaminationEnabled`: деконтаминация переписана. `DecontaminationStatus`
  вынесен в пространство `LightContainmentZoneDecontamination` (`None` -> `Countdown`, `Forced` -> `Decontaminating`, числа те же);
  `_nextPhase` (индекс) -> индекс `_currentPhase` в `DecontaminationPhases`; `GetServerTime` -> `DecontaminationController.ElapsedTime`.
- `AlphaWarheadController.RpcShake` переименован в `RpcDetonate` (тот же клиентский эффект: тряска, туман, ачивка).
- `Warhead.Lever`: поля `lever` у панели нет (рычаг анимируется аниматором) — возвращается объект `InteractableCollider` рычага
  (`PanelColliderId.Lever`) панели, `null`, если не найден.
- `Player.PlayShieldBreakSound`: `ShieldBreakMessage.Target` (хаб) -> `TargetNetId`.
- `Scp079Role`: `Scp079Role.CurrentCamera`/`_curCamSync` -> `CurrentCameraSync.TryGetCurrentCamera/SetCurrentCamera`;
  `LockdownRoom` передаёт комнату текущей камеры в `ServerInitLockdown(room)` (раньше игра брала её сама);
  `ActivateTesla` — `RpcInstantBurst(TriggerReason.Scp079)`, при отсутствии камеры ничего не делает (раньше NRE).
- `TeslaGate`: `next079burst` -> `nextBurst`; `Rotation` = `transform.localRotation` (поле `localRotation` удалено, раньше его значение
  и записывалось в `localRotation` трансформа); `Trigger(true)`/`ForceTrigger` передают `TriggerReason.Custom`.
- `Primitive.Type`: тип игры стал `AdminToys.PrimitiveToyType` (значения 0–5 совпадают с `UnityEngine.PrimitiveType`, добавлены Cone/Triangle*).
  Публичный тип свойства оставлен `PrimitiveType`, преобразование приведением.

### Exiled.Events
- `CustomNetworkManager.OnClientStarted` переименован в `OnClientStart` (`Events.OnEnabled/OnDisabled`).
- `AnnouncingDecontamination`: в 15.0 `UpdateSpeaker` только плавно меняет громкость каждый кадр, объявление фазы делает
  `DecontaminationController.UpdateCountdown`. Патч перенесён туда: событие вызывается сразу после вычисления индекса текущей фазы
  (`num = DecontaminationPhases.IndexOf(_currentPhase)`), до отправки `DecontaminationAnnouncementMessage`. `announcementId` — индекс
  объявляемой фазы (раньше `_nextPhase`), `PhaseFunction` — `_currentPhase.Function` (раньше `_curFunction`).
- `RestartingRound`: сеттера `RoundRestart.IsRoundRestarting` больше нет (свойство только читает состояние). Рестарт раунда — один метод
  `RoundRestart.ServerRestartRound`; транспайлер вставляет `Server.OnRestartingRound()` сразу после `PoolManager.ReturnAllPoolObjects()` —
  то же место, где в 14.x выставлялся `IsRoundRestarting = true`.
- `OfflineModeIds`: `PlayerAuthenticationManager.Start` -> `OnStartClient` (хвост метода с `UserId = ...` в IL тот же).
- `InteractingGenerator`: `ServerInteract` переехал из `Scp079Generator` в виртуальный `GeneratorBase.ServerInteract` (наследник —
  ещё и новый `EmergencyGenerator`). Патч стоит на `GeneratorBase`; события EXILED (`ActivatingGenerator`, `StoppingGenerator`,
  `OpeningGenerator`, `ClosingGenerator`, `UnlockingGenerator`) вызываются только для `Scp079Generator` (`this as Scp079Generator`,
  проверка перед каждым событием), для аварийного генератора — оригинальная логика без событий, как до 15.0 (его не было).
  Якоря — те же `newobj` событий LabAPI; у `UnlockingGenerator` вставка перед `ldarg.1` следующего выражения (смещение −3, после `stloc.2`).
  Ветки `CancelButton` в 15.0 нет, второе место `StoppingGenerator` убрано.
- `GeneratorActivating`: сеттер `Engaged` — виртуальный в `GeneratorBase`; транспайлер заменён префиксом с той же логикой
  (только для `Scp079Generator`; при запрете — `_leverStopwatch.Restart()` и флаг не ставится).
- `Focus` (`Scp939.ChangingFocus`): у `Scp939FocusKeySync` нет своего `ServerProcessCmd` — он унаследован от
  `KeySyncSubroutine<Scp939Role>` (`base.ServerProcessCmd` + `IsKeyHeld = reader.ReadBool()`). Патч — префикс на
  `KeySyncSubroutine<Scp939Role>.ServerProcessCmd`; код метода общий для всех `KeySyncSubroutine<T>` ссылочных `T` (например, SCP-953),
  поэтому событие только для `Scp939FocusKeySync`. Префикс читает bool, вызывает событие; при запрете выходит, иначе возвращает позицию
  ридера и оригинал читает то же значение. Поведение как в 14.x: событие на каждую команду, при запрете состояние не меняется.
- `SavingVoice`: `MimicryRecorder.OnAnyPlayerKilled` удалён — рекордер стал `ScpKillAssistTracker<Scp939Role>`, сохранение голоса —
  `OnKillAssist(victim, dh)`. Патч — префикс на `MimicryRecorder.OnKillAssist`, `false` при запрете.
- `ElevatorTeleporting` (SCP-079): в 15.0 камера — локальная 4 (`Scp079Camera`), комната — `camera.Room`; якоря проверены по IL 15.0.
- `LockingDown` (SCP-079): комната — локальная 1 (`RoomIdentifier`), смещение перед первым `newobj` −3 (было −6); замена `_cost` прежняя.
- `DamagingWindow`, `Recontain`/`RecontainingEventArgs`: `BreakableWindow` -> `BreakableGlass` (IL `Damage` и `Recontain` в 15.0 тот же).
- `Detonation`: `RpcShake` -> `RpcDetonate` в якоре (позиция та же: сразу перед `WarheadEvents.OnDetonated`).
- Удалены фиксы, которые NW сделала в 15.0 сама:
  - `FixElevatorChamberAwake` — `AssignedDoors` заполняется лениво, `CurSequence` ставится в `Start` после дверей;
  - `NWFixScp096BreakingDoor` — `Scp096HitHandler.CheckDoorHit` в 15.0 сам выходит при `BreakableDoor.GetExactState() == 1`;
  - `FixPickupPreviousOwner` — `InventoryExtensions.ServerDropAmmo` в 15.0 сам ставит `PreviousOwner = new Footprint(inv._hub)`.

### Exiled.Loader
- Загрузка как плагина LabAPI 15.0 сверена с `LabApi.Loader.PluginLoader`: поиск наследников `Plugin` в сборке, `Plugin<TConfig>`,
  `Enable/Disable`, `Priority`, `PathManager`, `PluginLoader.Dependencies`, `YamlConfigParser` — без изменений.
  `RequiredApiVersion => LabApiProperties.CurrentVersion` — `static readonly` (1.2.0), читается в рантайме, проверка мажорной версии проходит.
- `LabApi.Events.EventManager` в 15.0 удалён (события — `LabEvent` с приоритетами); форк его не вызывает
  (единственное упоминание — закомментированный старый `OfflineModeJoin`), подписки `+=` на `LabApi.Events.Handlers.*` собираются как есть.

## Изменения публичного API

- `IStructureSync.PositionSync`, `Locker/Generator/Workstation.PositionSync`: тип `StructurePositionSync` -> `SpawnableStructure`
  (типа больше нет; плагины FLX это свойство не используют).
- `Window`: `IWrapper<BreakableWindow>` -> `IWrapper<BreakableGlass>`, `Base`, `Get(BreakableGlass)`, `TryGet(BreakableGlass, out Window)`.
- `Item.TierFlags` (`ItemTierFlags`) удалён вместе с типом игры; вместо него `Item.Rarity` (`ItemRarity`) и `Item.Flags` (`ItemFlags`).
  Плагины FLX `TierFlags` не используют.
- `Player.Reconnect`: значение по умолчанию `roundRestartType` — `RoundRestartType.ServerRebootRestart` (было `FullRestart`, которого нет).
- `DamagingWindowEventArgs(BreakableGlass, ...)` и `RecontainingEventArgs(BreakableGlass)` — тип параметра `BreakableWindow` -> `BreakableGlass`.
- `AnnouncingDecontaminationEventArgs.PhaseFunction`: тип `DecontaminationController.DecontaminationPhase.PhaseFunction` ->
  `LightContainmentZoneDecontamination.PhaseFunction` (вынесен игрой на уровень пространства имён, значения те же).

## Требует решения

- `Round.Restart(fastRestart: false)` больше не переподключает игроков: в 15.0 нет «медленного» рестарта раунда.
- `Player.Reconnect(reconnect: false)` — теперь просто отключение (`Connection.Disconnect`), экран клиента другой, чем в 14.x.
- `Lift.Bounds` по-прежнему вдвое меньше реальной кабины (так работало старое приведение игры); `RelativeBounds.Contains` учёл бы
  поворот и полный размер — но это изменит `Lift.Players`, `Lift.Get(Vector3)`, `IsInElevator`.
- `Window.Type` (`GlassType`) определяется по именам объектов стёкол и комнатам — имена в 15.0 не проверены в игре.
- `Warhead.Lever` — объект коллайдера рычага вместо трансформа рычага; проверить в игре, если кто-то двигает рычаг.
- `TeslaGate.Trigger/ForceTrigger` — какую причину (`TriggerReason`) слать клиенту для срабатывания из API: выбрана `Custom`.
- `SavingVoice`: в 14.x событие вызывалось на любую смерть не замьюченного игрока с согласием на запись — ещё до проверок «939 недавно
  бил жертву» и «убит своими». В 15.0 событие только когда голос реально сохраняется (`OnKillAssist`). Плагины FLX событие не используют.
- `GeneratorActivating`/`InteractingGenerator`: для `EmergencyGenerator` (новый генератор 15.0) события EXILED не вызываются —
  `Generator` API обёртывает только `Scp079Generator`. Нужна ли поддержка аварийного генератора в API — решить отдельно.

## Портированные патчи

Не собирались под 15.0 и перенесены (якоря и локальные сверены с IL 15.0 через `ildiff.py`):
- `Exiled.Events/Patches/Events/Map/AnnouncingDecontamination.cs` — новая цель `DecontaminationController.UpdateCountdown`.
- `Exiled.Events/Patches/Events/Map/GeneratorActivating.cs` — префикс на `GeneratorBase.Engaged` (setter).
- `Exiled.Events/Patches/Events/Player/InteractingGenerator.cs` — `GeneratorBase.ServerInteract`.
- `Exiled.Events/Patches/Events/Player/DamagingWindow.cs` — `BreakableGlass.Damage`.
- `Exiled.Events/Patches/Events/Scp079/ElevatorTeleporting.cs` — локальная камеры, `Scp079Camera.Room`.
- `Exiled.Events/Patches/Events/Scp079/LockingDown.cs` — локальная комнаты, смещение.
- `Exiled.Events/Patches/Events/Scp939/Focus.cs` — префикс на `KeySyncSubroutine<Scp939Role>.ServerProcessCmd`.
- `Exiled.Events/Patches/Events/Scp939/SavingVoice.cs` — префикс на `MimicryRecorder.OnKillAssist`.
- `Exiled.Events/Patches/Events/Server/RestartingRound.cs` — транспайлер `RoundRestart.ServerRestartRound`.
- `Exiled.Events/Patches/Events/Warhead/Detonation.cs` — якорь `RpcDetonate`.
- `Exiled.Events/Patches/Generic/OfflineModeIds.cs` — `PlayerAuthenticationManager.OnStartClient`.
- `Exiled.Events/Patches/Generic/LastTarget.cs` — только пространство имён `LastHumanTracker` (IL тот же).

Удалены (исправлено в игре): `Exiled.Events/Patches/Fixes/FixElevatorChamberAwake.cs`, `NWFixScp096BreakingDoor.cs`, `FixPickupPreviousOwner.cs`.

Только `using`/`cref` (код патча не менялся): `DisruptorFiring`, `ChangingWearables`, `GetAmmoLimitFix`, `NameTagDetailFix`,
`ServerHub330Fix`, `ServerHubMicroHidFix`, `ThrownCustomKeycardFix`, `GetCustomAmmoLimit`, `GetCustomCategoryLimit`, `CustomPermsDetailData`.
