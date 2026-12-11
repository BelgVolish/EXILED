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

## Изменения публичного API

- `IStructureSync.PositionSync`, `Locker/Generator/Workstation.PositionSync`: тип `StructurePositionSync` -> `SpawnableStructure`
  (типа больше нет; плагины FLX это свойство не используют).
- `Window`: `IWrapper<BreakableWindow>` -> `IWrapper<BreakableGlass>`, `Base`, `Get(BreakableGlass)`, `TryGet(BreakableGlass, out Window)`.
- `Item.TierFlags` (`ItemTierFlags`) удалён вместе с типом игры; вместо него `Item.Rarity` (`ItemRarity`) и `Item.Flags` (`ItemFlags`).
  Плагины FLX `TierFlags` не используют.
- `Player.Reconnect`: значение по умолчанию `roundRestartType` — `RoundRestartType.ServerRebootRestart` (было `FullRestart`, которого нет).

## Требует решения

- `Round.Restart(fastRestart: false)` больше не переподключает игроков: в 15.0 нет «медленного» рестарта раунда.
- `Player.Reconnect(reconnect: false)` — теперь просто отключение (`Connection.Disconnect`), экран клиента другой, чем в 14.x.
- `Lift.Bounds` по-прежнему вдвое меньше реальной кабины (так работало старое приведение игры); `RelativeBounds.Contains` учёл бы
  поворот и полный размер — но это изменит `Lift.Players`, `Lift.Get(Vector3)`, `IsInElevator`.
- `Window.Type` (`GlassType`) определяется по именам объектов стёкол и комнатам — имена в 15.0 не проверены в игре.
- `Warhead.Lever` — объект коллайдера рычага вместо трансформа рычага; проверить в игре, если кто-то двигает рычаг.
- `TeslaGate.Trigger/ForceTrigger` — какую причину (`TriggerReason`) слать клиенту для срабатывания из API: выбрана `Custom`.

## Портированные патчи

