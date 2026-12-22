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
  В 14.x повторный `InitiateRoundRestart` во время идущего рестарта выходил по `IsRoundRestarting`; в 15.0 у `ServerRestartRound`
  такой защиты и самого свойства нет. Восстановлено флагом `Round.IsRestarting` (internal): ставится при первом рестарте раунда
  (патч `RestartingRound`), сбрасывается при загрузке лобби (`WaitingForPlayers`, хост-хаб пересоздаётся на каждый рестарт —
  `CharacterClassManager.Start` пишет «Waiting for players...» после `ServerRoundRestartOperation`, проверено по логу стенда).
  Повторный `Round.Restart` (и `Server.Restart`) только меняет `StopNextRound`, как в 14.x. Отличие от 14.x: повторный вызов
  не дёргает ещё раз LabAPI `RoundRestarted` и `ReturnAllPoolObjects` (в 14.x они стояли до проверки флага).
  Повторные вызовы из самой игры (RA `roundrestart` во время авто-рестарта) EXILED не перехватывает — это поведение игры 15.0.
- `ExplosionDamageHandler` получил параметр жертвы (15.0 берёт броню жертвы, 14.x брала броню атакующего). Чтобы урон не изменился,
  в `Player.Hurt(attacker, damage, force, armorPenetration)` вторым аргументом передаётся `attacker.Footprint` — снижение урона по броне
  атакующего, как в 14.x. В `GenericDamageHandler(DamageType.Explosion)` `armorPenetration = 0`, конструктор игры (и в 14.x, и в 15.0)
  при 0 сразу выходит и броню не читает — там передаётся footprint цели, на урон это не влияет.
- `Generator`: `HasFlag` стал статическим в `GeneratorBase`; `_lastActivator` -> свойство `LastActivator`.
- `Lift.AnimationTime`: в 14.x `_animationTime` — длительность каждой из двух фаз (`MovingAway`, затем `Arriving` с перезапуском
  секундомера), поездка = `2 × (_animationTime − lag)`. В 15.0 `_travelTime` — вся поездка одним секундомером (переход фаз по
  `_teleportRelativeTime`), поездка = `_travelTime − lag`. Чтобы значение и скорость лифта остались как в 14.x:
  `get => (_travelTime + lag) / 2`, `set => _travelTime = 2 × value − lag`, `lag = _serverLagCompensation` (на сервере
  `TargetLagCompensation` равен ему). Так `LiftTime` FLX-Utiles и `MoveTime` дают те же секунды. `RotationTime` — `_rotationTime`
  у `StandardElevatorChamber` (у других видов лифта 15.0 поворота нет -> 0); смысл числа сменился (14.x — доля полупути,
  15.0 — доля всей поездки), в FLX не используется. `Bounds`: явного приведения `RelativeBounds -> Bounds` больше нет,
  оставлено то же значение, что давало старое приведение: `new Bounds(Origin, Extents)`.
- `Map.DecontaminationState/RemainingDecontaminationTime/IsDecontaminationEnabled`: деконтаминация переписана. `DecontaminationStatus`
  вынесен в пространство `LightContainmentZoneDecontamination` (`None` -> `Countdown`, `Forced` -> `Decontaminating`, числа те же);
  `_nextPhase` (индекс) -> индекс `_currentPhase` в `DecontaminationPhases`; `GetServerTime` -> `DecontaminationController.ElapsedTime`.
- `AlphaWarheadController.RpcShake` переименован в `RpcDetonate` (тот же клиентский эффект: тряска, туман, ачивка). Но в 15.0
  `OnDetonated` вызывается из `UserCode_RpcDetonate` (в 14.x — прямо в `Detonate`), а хост сам исполняет свой ClientRpc: широковещательный
  `RpcDetonate` на сервере запустил бы обработчики настоящего взрыва (`WaveManager` — таймеры волн, `EmergencyGenerator`,
  `Scp079LostSignalHandler`). Поэтому `Warhead.Shake()`/`Shake(bool)` и `Map.WarheadExplosionEffect` шлют RPC только клиентам —
  `Player.SendWarheadExplosionEffect` (адресный `SendFakeTargetRpc`) каждому из `Player.List`, как `RpcShake` в 14.x без серверных эффектов.
- `Role.Create`: новые роли 15.0 `Scp953` (`FpcStandardScp`, выпадает обычной SCP при отсутствии 079) и `DrivableChaosCar`
  (`ChaosCarRole : PlayerRoleBase`) уходили в `throw` и обрывали `InitializeNewRole` (транспайлер `ChangingRoleAndSpawned`).
  Добавлены обёртки `Scp953Role` (`FpcRole`, `ISubroutinedScpRole`, `IHumeShieldRole`) и `ChaosCarRole` (`Role`, `IVoiceRole`).
  `RoleExtensions.GetTeam`: `Scp953` -> `Team.SCPs`, `DrivableChaosCar` -> `Team.OtherAlive` (как `Team` ролей игры).
- `MirrorExtensions.SyncVarDirtyBits/RpcFullNames`: в 15.0 сетевые типы разнесены по `Northwood.SCPSL` и `Assembly-CSharp`
  (`SqueakSpawner`); сканируются обе сборки, иначе `SendFakeSyncVar/SendFakeTargetRpc` для них падали с `KeyNotFoundException`.
- `Warhead.Lever`: поля `lever` у панели нет (рычаг анимируется аниматором) — возвращается объект `InteractableCollider` рычага
  (`PanelColliderId.Lever`) панели, `null`, если не найден.
- `Player.PlayShieldBreakSound`: `ShieldBreakMessage.Target` (хаб) -> `TargetNetId`.
- `Scp079Role`: `Scp079Role.CurrentCamera`/`_curCamSync` -> `CurrentCameraSync.TryGetCurrentCamera/SetCurrentCamera`;
  `LockdownRoom` передаёт комнату текущей камеры в `ServerInitLockdown(room)` (раньше игра брала её сама);
  `ActivateTesla` — `RpcInstantBurst(TriggerReason.Scp079)`, при отсутствии камеры ничего не делает (раньше NRE).
- `TeslaGate`: `next079burst` -> `nextBurst`; `Rotation` = `transform.localRotation` (поле `localRotation` удалено, раньше его значение
  и записывалось в `localRotation` трансформа); `Trigger(true)`/`ForceTrigger` передают `TriggerReason.Custom`.
- `Map.StartDecontamination`: в 15.0 `FinishDecontamination` (private) только блокирует лифты и шлёт бродкаст — газ и урон включает
  статус `Decontaminating`. Метод теперь ставит `DecontaminationOverride = DecontaminationStatus.Decontaminating` (сеттер сам вызывает
  `FinishDecontamination`), как в 14.x: газ, урон, лифты, бродкаст и событие `Map.Decontaminating`.
- Проверка доступа: `Exiled.API` собран против настоящей (не publicized) `Northwood.SCPSL.dll` и сравнён с 14.x против настоящей
  `Assembly-CSharp.dll`. Обращений к непубличным членам игры в коде C# — ~500 и в 14.x, и в 15.0; новых в 15.0 — 9, все — замена
  такого же непубличного члена 14.x (`GeneratorBase.HasFlag/LastActivator`, `PanelColliderId`, `BreakableGlass.ServerDamageWindow/_preventScpDamage`,
  `_currentPhase`, `_travelTime`, `_rotationTime`, `nextBurst`). Класс риска не изменился.
- `Primitive.Type`: тип игры стал `AdminToys.PrimitiveToyType` (значения 0–5 совпадают с `UnityEngine.PrimitiveType`, добавлены Cone/Triangle*).
  Публичный тип свойства оставлен `PrimitiveType`, преобразование приведением.

### Exiled.Events
- `CustomNetworkManager.OnClientStarted` переименован в `OnClientStart` (`Events.OnEnabled/OnDisabled`).
- `AnnouncingDecontamination`: в 15.0 `UpdateSpeaker` только плавно меняет громкость каждый кадр, объявление фазы делает
  `DecontaminationController.UpdateCountdown`. Патч перенесён туда: событие вызывается сразу после вычисления индекса текущей фазы
  (`num = DecontaminationPhases.IndexOf(_currentPhase)`), до отправки `DecontaminationAnnouncementMessage`. `announcementId` — индекс
  объявляемой фазы (раньше `_nextPhase`), `PhaseFunction` — `_currentPhase.Function` (раньше `_curFunction`).
  Отличие от 14.x: условие `_justJoinedCooldown >= 10` (первые ~10 с раунда объявление и событие на сервере подавлялись) в 15.0
  перенесено игрой на клиент (`_joinedAnnouncementCooldown` в `OnClientAnnouncementReceived`); серверный `UpdateCountdown` его не проверяет,
  поэтому событие может прийти и в эти секунды. Кулдаун на сервере не добавлен — его нет и в самой игре; слушателей в FLX нет.
- `RestartingRound`: свойства `RoundRestart.IsRoundRestarting` в 15.0 нет. Рестарт раунда — один метод
  `RoundRestart.ServerRestartRound`; транспайлер вставляет вызов сразу после `PoolManager.ReturnAllPoolObjects()` — то же место,
  где в 14.x выставлялся `IsRoundRestarting = true`. Как в 14.x, событие (и внутренняя очистка `Handlers.Internal.Round.OnRestartingRound`)
  вызывается один раз за рестарт и не вызывается на `sr`/`softrestart`: в 14.x `SoftRestartCommand` звал `ChangeLevel` напрямую, а сеттер
  срабатывал только на переходе false->true. В 15.0 `sr` идёт через `ServerRestartRound(noShutdownMessage: true)` (единственный вызов с `true`),
  поэтому событие пропускается при `noShutdownMessage` и при уже поднятом `Round.IsRestarting` (см. `Round.Restart`).
- `OfflineModeIds`: `PlayerAuthenticationManager.Start` -> `OnStartClient` (хвост метода с `UserId = ...` в IL тот же).
- `InteractingGenerator`: `ServerInteract` переехал из `Scp079Generator` в виртуальный `GeneratorBase.ServerInteract` (наследник —
  ещё и новый `EmergencyGenerator`). Патч стоит на `GeneratorBase`; события EXILED (`ActivatingGenerator`, `StoppingGenerator`,
  `OpeningGenerator`, `ClosingGenerator`, `UnlockingGenerator`) вызываются только для `Scp079Generator` (`this as Scp079Generator`,
  проверка перед каждым событием), для аварийного генератора — оригинальная логика без событий, как до 15.0 (его не было).
  Якоря — те же `newobj` событий LabAPI; у `UnlockingGenerator` вставка перед `ldarg.1` следующего выражения (смещение −3, после `stloc.2`).
  Ветки `CancelButton` в 15.0 нет, второе место `StoppingGenerator` убрано.
- `GeneratorActivating`: сеттер `Engaged` — виртуальный в `GeneratorBase`; транспайлер заменён префиксом с той же логикой
  (только для `Scp079Generator`; при запрете — `_leverStopwatch.Restart()` и флаг не ставится). Приватные поля — через инъекцию
  Harmony (`____leverStopwatch` и др.). В 14.x после сеттера `ServerUpdate` сам делал `Activating = false`, в 15.0 этой строки нет —
  поэтому при запрете из `ServerUpdate` (`ActivationReady && _currentTime >= _totalActivationTime`) префикс ставит `Activating = false`,
  иначе генератор каждые `_leverDelay` секунд пробовал бы включиться снова. Запрет из `Scp079Recontainer` — как в 14.x, только `Restart`.
- `Decontaminating`: в 15.0 газ и урон идут из `Update` по `DecontaminationOverride == Decontaminating`, а `FinishDecontamination`
  вызывается уже из сеттера этого статуса — запрет внутри него не остановил бы газ. Патч — префикс на сеттер
  `DecontaminationController.DecontaminationOverride`: при `value == Decontaminating` вызывается `Map.Decontaminating`, при запрете
  сеттер пропускается: ни газа, ни урона, ни блокировки лифтов, как при `IsAllowed = false` в 14.x. Отличие от 14.x — сетевой статус:
  в 14.x к моменту события `Network_decontaminationOverride` уже был `Forced` и уходил клиентам (UI/звук «идёт обеззараживание» без газа),
  в 15.0 отказ оставляет `Countdown` (выставить статус без газа нельзя — газ включает сам статус). Через сеттер идут
  все пути: финальная фаза отсчёта, RA `decontamination force`, LabAPI `Decontamination.Status`, `Map.StartDecontamination`.
- `Focus` (`Scp939.ChangingFocus`): у `Scp939FocusKeySync` нет своего `ServerProcessCmd` — он унаследован от
  `KeySyncSubroutine<Scp939Role>` (`base.ServerProcessCmd` + `IsKeyHeld = reader.ReadBool()`). Патч — префикс на
  `KeySyncSubroutine<Scp939Role>.ServerProcessCmd`; код метода общий для всех `KeySyncSubroutine<T>` ссылочных `T` (например, SCP-953),
  поэтому событие только для `Scp939FocusKeySync`. Префикс читает bool, вызывает событие; при запрете выходит, иначе возвращает позицию
  ридера и оригинал читает то же значение. Поведение как в 14.x: событие на каждую команду, при запрете состояние не меняется.
- `SavingVoice`: `MimicryRecorder.OnAnyPlayerKilled` переехал в базовый `KillAssistTracker<TRole>.OnAnyPlayerKilled` (private),
  сохранение голоса — `OnKillAssist`. Патч — префикс на `KillAssistTracker<Scp939Role>.OnAnyPlayerKilled` (только для `MimicryRecorder`)
  с теми же проверками, что стояли перед событием в 14.x: не замьючен (`VoiceChatMutes.IsMuted`) и согласие на запись
  (`VoiceChatPrivacySettings.CheckUserFlags`). Точка та же, что в 14.x: событие на каждую смерть «записываемого» игрока до проверок
  «939 недавно бил» и «убит своими»; при запрете метод пропускается — голос не сохраняется.
- `ElevatorTeleporting` (SCP-079): в 15.0 камера — локальная 4 (`Scp079Camera`), комната — `camera.Room`; якоря проверены по IL 15.0.
- `LockingDown` (SCP-079): комната — локальная 1 (`RoomIdentifier`), смещение перед первым `newobj` −3 (было −6); замена `_cost` прежняя.
- `DamagingWindow`, `Recontain`/`RecontainingEventArgs`: `BreakableWindow` -> `BreakableGlass` (IL `Damage` и `Recontain` в 15.0 тот же).
- `Detonation`: `RpcShake` -> `RpcDetonate` в якоре (позиция та же: сразу перед `WarheadEvents.OnDetonated`).
- Удалены фиксы, которые NW сделала в 15.0 сама:
  - `FixElevatorChamberAwake` — `AssignedDoors` заполняется лениво, `CurSequence` ставится в `Start` после дверей;
  - `NWFixScp096BreakingDoor` — `Scp096HitHandler.CheckDoorHit` в 15.0 сам выходит при `BreakableDoor.GetExactState() == 1`;
  - `FixPickupPreviousOwner` — `InventoryExtensions.ServerDropAmmo` в 15.0 сам ставит `PreviousOwner = new Footprint(inv._hub)`;
  - `Fix106RegenerationWithScp244` — `Hypothermia.CanBeAffected` в 15.0 сам пропускает SCP-106 в сталке (якоря `SpawnProtected.CheckPlayer`
    в `Update` больше нет, патч упал бы с `InvalidCastException`);
  - `FixScp1507DestroyingDoor` — `Scp1507AttackAbility.TryAttackDoor` сам передаёт `new Footprint(Owner)` (`initobj` нет, `RemoveRange(-2, 3)` упал бы);
  - `QueryProcessorNullUserIdFix` — `QueryProcessor.OnDestroy` в 15.0 сам проверяет `!string.IsNullOrEmpty(_sender.OutputId)` (это условие префикса).

### Рантайм стенда beta15 (11.12.2026, `_tools/exiled_runtime_20261211.md`)
- Причина 401 NRE в `Scp079HolidayCameraManager.Scp079CameraOnInstanceCreated`, NRE в `RoomLightControllersList.Postfix` и
  `ArgumentException` «same key BreakableGlass» — одна. В 15.0 поверхность — комната `SurfaceZone_ArtPass` (`RoomName.SzExterior`), внутри
  неё вложены `RoomIdentifier` `SZ_GATE_A`, `SZ_GATE_B`, `SZ_CASSIE_ROOM`, `SZ_GARAGE` (все `NotAlignedWithGrid`). Транспайлер `RoomList`
  создавал `Room` на каждый `RoomIdentifier`, `InternalCreate` брал стёкла через `GetComponentsInChildren` — стекло вложенной комнаты
  попадало и во внешнюю, второй `Window` падал на `BreakableWindowToWindow.Add`. Исключение (стек в логе: `RegisterCoords_Patch0` <-
  `OnMapgenPhase` <- `SeedSynchronizer.GenerateLevel`) выходило из мультикаст-вызова `OnGenerationStage(RoomCoordsRegistrations)`:
  остальные комнаты не получали `Room`, а следующие фазы (`ParentRoomRegistration` -> `Scp079InteractableBase.RegisterIds` и далее) не шли
  вовсе — `Scp079Camera.Room` оставался `null` (NRE праздничного менеджера камер), у части `RoomLightController` не было `Room`.
  Транспайлер `CameraList` не виноват: IL `OnRegistered` 15.0 тот же по структуре, вставка перед первым `ret` корректна.
- Исправление — как в 14.x вся поверхность одна `Room` `RoomType.Surface`: вложенный `RoomIdentifier` своей `Room` не получает
  (`Room.CreateComponent`), `Room.Get(RoomIdentifier)` для него возвращает внешнюю `Room` (`GetComponentInParent<Room>`). Стёкла, двери,
  камеры, динамики, свет частей поверхности — во внешней `Room`. Прямые `RoomIdentifierToRoom[...]` в `CameraList`, `SpeakerInRoom`,
  `DoorList` заменены на `Room.Get` (двери между частью поверхности и внешней комнатой — `Distinct`). `CurrentRoom.Type == Surface`,
  `Room.Get(RoomType.Surface)`, `Room.List.First(Type == Surface)` дают одну комнату, как в 14.x. Позиция `Surface` — (0, 300, 0).
  `CreateComponent` ловит исключение `InternalCreate` и пишет `Log.Error`: ошибка EXILED больше не обрывает генерацию карты.
- `GraphicsBuffer ArgumentException` (`VFXParticleCollider.Start`, 9 на раунд) — тоже следствие оборванной генерации (наше, не игры):
  после исправления 0 в обоих раундах, на ванилле 0. `ArgumentNullException ... shader` (`HDAdditionalLightData.Awake`, 9 на раунд) — игра,
  есть и на ванилле.
- `RoomType` 15.0: варианты прежних комнат — прежний тип (`LCZ_TCross_Closet` -> `LczTCross`, `LCZ_Curve_Closet` -> `LczCurve`,
  `HCZ_Corner_Deep Variant N` -> `HczCornerDeep`, `SurfaceZone_ArtPass` -> `Surface`); новые комнаты со своим `RoomName` — новые значения в
  конце enum: `LczCheckpointC` (`LCZ_ChkpC`), `HczElevatorC` (`HCZ_ChkpC`, как `HCZ_ChkpA/B` -> `HczElevatorA/B`), `LczPlants2` (`LCZ_Plants_2`,
  вторая оранжерея — на карте вместе с `LCZ_Plants`). Имени `Outside` в 15.0 нет.
- `GlassType`: имена стёкол 15.0 общие (`LCZ/HCZ/EZ Breakable Glass`, `Checkpoint Breakable Glass`, `HCZ Armored ...`, `BreakableGlass_NN`),
  тип определяется по комнате, как и раньше было по сути (в каждой комнате 14.x — свой тип): `LczGlassBox` -> `GR18`, `Lcz330`, `LczPlants`,
  `Hcz049`, `HczHid`, `HczEzCheckpointA/B`, `HczLoadingBay`, `Hcz127`, `HczTestRoom`; в `Hcz079` `HCZ Recontainment Button ...` -> `Scp079Trigger`,
  остальное -> `Scp079`. Новые (в конец): `Plants2`, `GateB` (в 14.x в `EzGateB` стёкол не было), `Surface`. 54 UNKNOWN -> 0.
- `DoorType`: NW повесила табличку `GATE_B` на гермодвери `EZ_GateA` и `CHECKPOINT_LCZ_B` на чекпоинт `LCZ_ChkpC` — по комнате дают
  `GateA` и новый `CheckpointLczC` (так же форк уже обходит `CHECKPOINT_EZ_HCZ_A` в чекпоинте B). Безымянные двери поверхности —
  `SurfaceDoor` (значение было, `[Obsolete]` «never been in the game» снят, номер прежний). `LCZ PortallessBreakableDoor` в `LCZ_ChkpC` —
  `Checkpoint`, как в чекпоинтах A/B. Новые (в конец): `CheckpointLczC`, `ElevatorLczC`, `ElevatorScp914`, `ElevatorMiniwave`,
  `EzGateBCheckpoint`, `SurfaceGateA/B`, `SurfaceCassieRoller/Exterior/Chamber`, `SurfaceGarage`, `Scp914KeycardDoor`, `GateBCloset`.
  `IsCheckpoint`/`IsElevator` дополнены. `ElevatorType` (в конец): `LczC`, `Scp914`, `Miniwave`. Unknown-дверей на стенде — 0.
- `ClientStarted`: у сетевых префабов `ChaosShoes`/`ClassDShoes`/`GuardShoes`/`MTFShoes`/`ScientistShoes` нет `NetworkBehaviour`, только
  `NetworkIdentity` — берётся она, ошибка «Failed to get component» ушла (остаётся предупреждение `Missing prefab in PrefabType`, как у других).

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

- Добавлены значения enum (только в конец, числа прежних не сдвинуты): `RoomType.LczCheckpointC/HczElevatorC/LczPlants2`,
  `GlassType.Plants2/GateB/Surface`, `ElevatorType.LczC/Scp914/Miniwave`, 13 значений `DoorType` (см. «Рантайм стенда beta15»);
  `DoorType.SurfaceDoor` больше не `[Obsolete]`.
- `Room.Get(RoomIdentifier)` для вложенной комнаты (части поверхности) возвращает внешнюю `Room`; у вложенных `RoomIdentifier` своей `Room` нет.

## Требует решения

API (из порта компиляции):
- `Round.Restart(fastRestart: false)` больше не переподключает игроков: в 15.0 нет «медленного» рестарта раунда.
- `Player.Reconnect(reconnect: false)` — теперь просто отключение (`Connection.Disconnect`), экран клиента другой, чем в 14.x.
- `Lift.Bounds` по-прежнему вдвое меньше реальной кабины (так работало старое приведение игры); `RelativeBounds.Contains` учёл бы
  поворот и полный размер — но это изменит `Lift.Players`, `Lift.Get(Vector3)`, `IsInElevator`.
- `DoorType` 14.x, которых нет на карте 15.0 (поверхность переделана): `EscapePrimary`, `EscapeSecondary`, `EscapeFinal`, `SurfaceGate`,
  `NukeSurface` — дверей с такими табличками (`ESCAPE_*`, `SURFACE_GATE`, `SURFACE_NUKE`) в 15.0 нет, `Door.Get` вернёт `null`.
  Используют: FLX-Utiles (`UnlockedDoors = [EscapeFinal]`), MiniGame (`SurvivalOfTheFittest` — `EscapePrimary`, `MtfVsChaos` — `SurfaceGate`),
  NETLOG (`SurfaceGate`). Аналог в 15.0 выбрать по игре (кандидаты — `SurfaceGateA/B`, `SurfaceCassie*`, `SurfaceGarage`).
  Таблички `914` в 15.0 тоже нет (`/doorslist` на стенде) — `Scp914Gate` не выдаётся. Используют: MiniGame (`OpenWays`, `Vip`,
  `CaptureTheFlag`, `BreachRecovery`, `DelayedBreach`, `IsAnInstantBreach`), NETLOG (`Facility`), `access_set` в `7777-config.yml`.
- Gate A в 15.0 — две гермодвери (`Keycard Pryable GateDoor (2)`/`(3)`), обе `DoorType.GateA`; `Door.Get(DoorType.GateA)` вернёт одну
  (Titans в MiniGame запирает одну). Стёкол в `EZ_GateA` больше нет — `GlassType.GateAPit/GateAArmory` не выдаются.
- `CameraType`: ~40 камер 15.0 без типа (`[Camera] Add CameraType entry`): вся поверхность (GATE A/B, CASSIE, GARAGE, SITE-02), 914 (лифт,
  лестница, коридор), 173 (`PT *`), чекпоинты C, `GREENHOUSE 2`. Плагины FLX используют только зонные `CameraType.Lcz/Hcz/Ez/EzArm/Sz`
  и две камеры 079. Добавлять ли значения (в конец enum) — решить отдельно.
- `PrefabType`: в 15.0 ~25 сетевых префабов без значения (`Missing prefab in PrefabType`: новые двери/лифты, `*Shoes` и др.) — как и
  в 14.x при выходе новых префабов, только предупреждение.
- `Warhead.Lever` — объект коллайдера рычага вместо трансформа рычага; проверить в игре, если кто-то двигает рычаг.
- `TeslaGate.Trigger/ForceTrigger` — какую причину (`TriggerReason`) слать клиенту для срабатывания из API: выбрана `Custom`.
- `GeneratorActivating`/`InteractingGenerator`/`GeneratorList`: для `EmergencyGenerator` (новый генератор 15.0) события EXILED не вызываются,
  `Generator` API обёртывает только `Scp079Generator`; так же новый `PersonnelLocker` не оборачивается в `Locker`. Нужна ли поддержка — решить отдельно.

Патчи (из сверки срезов):
- `Hurting`: после `Hurt` значение `ev.HandlerOutput` пишется в `stloc.1` (`IDamageHandlerProcessingRole`), а не в `stloc.3`, поэтому смена
  `HandlerOutput` в обработчике `Hurt` ни на что не влияет. Ошибка была и в 14.x, и в апстриме; исправление изменит поведение — не правлено.
- `AnnouncingDecontamination`: в 15.0 после последней фазы `_currentPhase = phases[min(num+1, len-1)]`; если последняя фаза — `Final`, игра
  может повторять объявление (и событие) каждый кадр. Данные фаз лежат в сцене — проверить на сервере. Слушателей в FLX нет.
- `DyingAndDied`: отмена `Dying` теперь — `KillPlayer` возвращает `false`; в 14.x `DealDamage` после отмены всё равно вызывал LabAPI `Death`
  и возвращал `true`. Прямые вызовы `KillPlayer` (`Player.Kill`) в 15.0 сами проходят LabAPI `Dying` и `OnAnyPlayerDied` (изменение игры).
- `BreakingScp2176`: в 15.0 игра не разбивает SCP-2176, брошенный SCP (`IsPreviousOwnerAnScp`); событие EXILED стоит раньше проверки и придёт,
  а эффекта не будет. Касается SCP-ролей с инвентарём (SCP-035 на LRP). Аналогично светошумовая, брошенная SCP, в 15.0 не срабатывает
  (проверка игры стоит до вставки EXILED — события нет).
- `NameTagDetailFix`: в 15.0 `NametagDetail.WriteNewPickup` сам пишет имя кастомной карты; наш ранний `ret` оставлен ради поведения 14.x
  (пустое имя — пустое, а не случайное) и обходит обрезку игры до 100 символов.
- `ChangedRoom`: NW убрали ранний выход `ValidateCache` при `RoundRestart.IsRoundRestarting` — `RoomChanged` (и LabAPI, и EXILED) может
  прийти во время рестарта раунда.
- `ChangingLeverStatus`: в 15.0 кулдаун рычага (`_lastSwitchTime`) ставится до событий — запрет EXILED, как и запрет LabAPI, его тратит.
- `QueryProcessorNullUserIdFix` удалён: в 15.0 (с патчем или без) при выходе игрока с UserId в ServerLogs и консоль пишется
  «… disconnected from IP address …» — изменение NW.
- `RoleAppearance`: держится на том, что `PlayerRoleBase.Serialize` пишет данные только владельцу; если NW добавят override, пишущий данные
  и чужим, подмену внешности придётся дополнить.
- Не проверено в игре: события генераторов, `Focus`/`SavingVoice` SCP-939, `AnnouncingDecontamination`, `Decontaminating`,
  `RestartingRound`, `VoiceChatting`, `ProcessDisarmMessage`, `DyingAndDied`, `Shot`, `CameraList`. IL сверен через `ildiff.py` и декомпиляцию.

### Механики, удалённые в 15.0 (feature_removed_in_15)
- Кнопка отмены генератора (`GeneratorColliderId.CancelButton`) — второе место `StoppingGenerator` в `InteractingGenerator` убрано.
- «Медленный» рестарт раунда (`RoundRestartType.FullRestart`) — см. `Round.Restart`, `Player.Reconnect`.
- `ItemTierFlags`, `StructurePositionSync` — см. «Изменения публичного API».
Патчей с удалённой целью без замены нет: все `REMOVED` в `_tools/exiled_triage_after.md` — либо ложные срабатывания сортировщика
(члены `Exiled.API.Features.Round`/`Handlers.*` приняты за LabAPI, смена сборки типа), либо цели, перенесённые выше.

## Портированные патчи

Сверка всех патчей `Exiled.Events`, у которых цель в 15.0 изменилась (`CHANGED`/`REMOVED`/`ADDED-ONLY`/не распознана в `_tools/exiled_triage.md`).
Пути — от `EXILED/Exiled.Events/Patches/`. Статусы: `ported` — патч изменён; `ok_unchanged` — правки не нужны, якоря и локальные сверены
с IL 15.0; `removed` — удалён, NW исправили в 15.0; «(инт.)» — сверено при интеграции. Патчи с целью `SAME` (IL не изменился) не перечислены.

| Файл | Статус | Суть |
|---|---|---|
| `Events/Cassie/SendingCassieMessage.cs` | ok_unchanged | Вставка в начало `PlayNewAnnouncement`, до нового LabAPI `CassiePlayingAnnouncement`; пропуск `CassieScpTerminationAnnouncement` прежний. LabAPI-событие не взято: такого пропуска у него нет |
| `Events/Item/ChangingAmmo.cs` | ok_unchanged | Выключен ещё в 14.x (`HarmonyPatch` закомментирован), событие не вызывается — как раньше |
| `Events/Item/Inspect.cs` | ok_unchanged | 5 целей; в `KeycardItem`/`JailbirdItem` сменились имена лямбд и namespace `BlockedInteraction`, якоря те же |
| `Events/Item/JailbirdPatch.cs` | ok_unchanged | Якорь `ReadByte`+2 и `ret` прежние; EXILED раньше LabAPI `ProcessingJailbirdMessage` |
| `Events/Item/KeycardInteracting.cs` | ok_unchanged | Якоря прежние; `ev.IsAllowed` уходит в `canOpen` нового LabAPI `ThrownKeycardInteractingDoor`. LabAPI-событие не взято: не обходит проверку замка |
| `Events/Map/AnnouncingChaosEntrance.cs` | ok_unchanged | Цели SAME; `REMOVED` в сортировке — ложное |
| `Events/Map/AnnouncingDecontamination.cs` | ported | Цель — `DecontaminationController.UpdateCountdown` после вычисления индекса фазы; добавлен фильтр `AnnouncementLine != null`, как в 14.x |
| `Events/Map/AnnouncingNtfEntrance.cs` | ok_unchanged | Сменилась только сборка `HolidayType`; якорь и локальные 0/2/3 прежние |
| `Events/Map/BreakingScp2176.cs` | ok_unchanged | Вставка в начало `ServerShatter`; новое правило игры для 2176 от SCP — см. «Требует решения» |
| `Events/Map/Decontaminating.cs` | ported | Префикс на сеттер `DecontaminationOverride` (см. «Решения порта»); старый транспайлер упал бы и не останавливал газ |
| `Events/Map/ExplodingFlashGrenade.cs` | ported | Якоря прежние; в сбор целей добавлен пропуск `IFlashbangImmunityRole { FlashbangImmunity: true }` (SCP-106, SCP-953), иначе иммунитет 15.0 терялся |
| `Events/Map/ExplodingFragGrenade.cs` | ok_unchanged | Начало `Explode` до цикла не изменилось |
| `Events/Map/FillingLocker.cs` | ported | `SpawnItem(ItemType, int, ushort ammoAmount)`; вставка забирает метки — иначе событие пропускалось для всех предметов, кроме патронов |
| `Events/Map/Generating.cs` | ok_unchanged | Изменилось только `MapGenerated` (поле → свойство) |
| `Events/Map/GeneratorActivating.cs` | ported | Префикс на `GeneratorBase.Engaged`; поля через инъекцию Harmony; при запрете из `ServerUpdate` — `Activating = false` |
| `Events/Map/SpawningRoomConnector.cs` | ok_unchanged (инт.) | `Spawn` SAME; в `GenerateLevel` ранний выход по `NetworkSceneManager` добавлен до переносимых 4 инструкций; фаза `ParentRoomRegistration` = 1 та же |
| `Events/Player/ActivatingWarheadPanel.cs` | ok_unchanged (инт.) | `CheckPermissions`+2 — та же точка перед LabAPI `UnlockingWarheadButton`; loc.0 = `canOpen` |
| `Events/Player/ChangedRoom.cs` | ok_unchanged (инт.) | Первый `op_Inequality`+2 — перед LabAPI `RoomChanged`, loc.2 = старая комната |
| `Events/Player/ChangingDisruptorMode.cs` | ok_unchanged (инт.) | `ReadBool`+1/+2 те же; событие до `SingleShotSelected`/`SendRpc` |
| `Events/Player/ChangingRoleAndSpawned.cs` | ok_unchanged (инт.) | Вставка в 0, `SetupPoolObject`+1 (перед новым `Deserialize`), `RoleChanged.Invoke`+1 — те же места; loc.0/loc.2 те же |
| `Events/Player/ChangingSpectatedPlayerPatch.cs` | ok_unchanged | Вставка в начало сеттера `SyncedSpectatedNetId`; LabAPI `OnServerSpectatorChanged` не взят — после записи и без старого id |
| `Events/Player/ConsumingItem.cs` | ported | Блок события — после проверок игры (новый блокировщик `ItemConsumption`), а не в индекс 0 |
| `Events/Player/DamagingDoor.cs` | ported | Якорь `get_RemainingHealth`−2: после LabAPI `DoorDamaging`, до вычитания HP; старый якорь давал битый IL (ошибка 14.x) |
| `Events/Player/DamagingWindow.cs` | ported | Цель `BreakableGlass.Damage`; при запрете `return false` (раньше `ret` с пустым стеком в bool-методе) |
| `Events/Player/DrinkingCoffee.cs` | ok_unchanged | IL SAME |
| `Events/Player/DroppingItem.cs` | ported | Тело переехало в `Inventory.ServerDropItem(ushort, bool)`, транспайлер тот же; события идут и из нового LabAPI `Player.ThrowItem` |
| `Events/Player/DryFire.cs` | ok_unchanged | `ShootOneBarrel`: якорь `stloc.1`−7 тот же |
| `Events/Player/DyingAndDied.cs` | ported | `KillPlayer: bool` с LabAPI внутри; `Dying` — перед `isinst IDeathRagdollModifier`, ragdoll — после `ServerSpawnRagdoll`, `Died` — после `SendToClient`; отказ → `return false` |
| `Events/Player/EnteringPocketDimension.cs` | ok_unchanged | Якорь — последний `ldsfld OnPlayerTeleported`, метки переносятся |
| `Events/Player/ExplodingMicroHID.cs` | ok_unchanged | Начало `ServerExplode` то же |
| `Events/Player/Hit.cs` | ok_unchanged | Перед последним `ret` `ServerPerformAttack`; RPC ушёл в вызывающий метод |
| `Events/Player/Hurting.cs` | ok_unchanged | `DealDamage` до `_hurtTimestamp` как в 14.x; ошибка `HandlerOutput` 14.x — см. «Требует решения» |
| `Events/Player/InteractingElevator.cs` | ok_unchanged | Вставка в индекс 0 обоих методов |
| `Events/Player/InteractingGenerator.cs` | ported | `GeneratorBase.ServerInteract`, события только для `Scp079Generator`; ветки `CancelButton` нет |
| `Events/Player/InteractingLocker.cs` | ok_unchanged | Поля переехали в `BaseLocker`, якорь тот же |
| `Events/Player/InteractingShootingTarget.cs` | ok_unchanged | IL SAME |
| `Events/Player/Left.cs` | ok_unchanged | Вставка в 0 — EXILED `Left` раньше LabAPI `PlayerLeaving` |
| `Events/Player/PickingUp330.cs` | ok_unchanged | Вставка в 0 со своим `return false` |
| `Events/Player/PreAuthenticating.cs` | ok_unchanged | IL совпадает целиком; `REMOVED` в сортировке — ложное (`ConnectionRequest` сменил сборку) |
| `Events/Player/ProcessDisarmMessage.cs` | ported | Removing — смещение −4 (перед `ldloc.0` после `stloc.s 4 = CanUndisarm`), условие «снимающий не связан» (`!referenceHub.inventory.IsDisarmed()`) — как в 14.x: события `RemovingHandcuffs`/`RemovedHandcuffs` идут и для тех, кому игра снять не даст (SCP и др.), `Removed` — без фактического снятия; Handcuffing — условие `CanStartDisarming` (проверка ушла после LabAPI `Cuffing`) |
| `Events/Player/ReceivingGunSound.cs` | ok_unchanged | IL SAME; `REMOVED` в сортировке — ложное |
| `Events/Player/ReceivingVoiceMessage.cs` | ok_unchanged | Якоря `ValidateReceive`−5/+10 и локальные 1/4/5 те же |
| `Events/Player/SavingByAntiScp207.cs` | ok_unchanged | Последний `ldloc.1`+1 тот же |
| `Events/Player/SearchingPickupEvent.cs` | ok_unchanged | Якоря и локальные 0/1/4 те же |
| `Events/Player/SendingAdminChatMessage.cs` | ok_unchanged | Изменения после точки вставки |
| `Events/Player/SendingValidRACommand.cs` | ok_unchanged | Изменён только `catch` |
| `Events/Player/Shot.cs` | ported | `ShotTarget`: якорь `ldfld DestructibleHitPair.Destructible`+2, destructible — loc.3 (loc.2 в 15.0 — `ReferenceHub`) |
| `Events/Player/Spawning.cs` | ok_unchanged | Префикс заменяет `SetPosition` целиком |
| `Events/Player/TogglingOverwatch.cs` | ok_unchanged | IL SAME |
| `Events/Player/VoiceChatting.cs` | ported | Метки с `ldarga` переносятся на вставку (иначе код был мёртвым); перед событием `CurrentChannel` = канал `ValidateSend`, как в 14.x |
| `Events/Scp049/FinishingSense.cs` | ok_unchanged | Вставка в начало `ServerLoseTarget`; FinishingSense2/3 SAME |
| `Events/Scp079/ChangingCamera.cs` | ok_unchanged | Якорь `newobj`−4 тот же |
| `Events/Scp079/ElevatorTeleporting.cs` | ported | Камера — loc.4 (`TryGetCurrentCamera`), `_cost` → `AuxiliaryPowerCost` |
| `Events/Scp079/InteractingTesla.cs` | ported | Якорь — последний `stloc.1`+1, после `teslaGate = ev.Tesla.Base` из LabAPI |
| `Events/Scp079/LockingDown.cs` | ported | Комната — loc.1, смещение −3 |
| `Events/Scp079/Pinging.cs` | ok_unchanged | Якоря в неизменной части |
| `Events/Scp079/Recontain.cs` | ok_unchanged | `BreakableWindow` → `BreakableGlass`, якоря те же |
| `Events/Scp079/RoomBlackout.cs` | ok_unchanged | Якоря и замены те же |
| `Events/Scp079/ZoneBlackout.cs` | ok_unchanged | Якоря и замены те же |
| `Events/Scp096/StartPryingGate.cs` | ok_unchanged | Якорь в неизменной части |
| `Events/Scp106/Attacking.cs` | ok_unchanged | `VerifyShot`+3 тот же, EXILED раньше LabAPI `Attacking` |
| `Events/Scp106/Stalking.cs` | ok_unchanged | Якоря те же |
| `Events/Scp1507/AttackingDoor.cs` | ok_unchanged | Якоря те же |
| `Events/Scp1507/SpawningFlamingos.cs` | ok_unchanged | Якоря те же |
| `Events/Scp173/BeingObserved.cs` | ported | Якорь — `Scp173ObserversTracker.GetObservationStatus` (туда вынесен `IsLooking`), смещение +4 то же |
| `Events/Scp173/BlinkingRequest.cs` | ok_unchanged | Сменились имя DisplayClass и тип стекла |
| `Events/Scp173/PlacingTantrum.cs` | ok_unchanged | Точка та же (проверки вынесены в `ValidatePlacement`) |
| `Events/Scp173/UsingBreakneckSpeeds.cs` | ok_unchanged | Сменилось только имя поля |
| `Events/Scp3114/Slapping.cs` | ok_unchanged | Вставка в начало `ServerPerformAttack`, как в 14.x |
| `Events/Scp939/Focus.cs` | ported | Префикс на `KeySyncSubroutine<Scp939Role>.ServerProcessCmd` (только `Scp939FocusKeySync`); LabAPI `Focused` без отказа — не подходит |
| `Events/Scp939/PlacedAmnesticCloud.cs` | ok_unchanged | Якорь `ServerSetup`−2 тот же |
| `Events/Scp939/PlacingAmnesticCloud.cs` | ok_unchanged | Якоря те же |
| `Events/Scp939/PlayingVoice.cs` | ok_unchanged | Сменилось только имя DisplayClass |
| `Events/Scp939/SavingVoice.cs` | ported | Префикс на `KillAssistTracker<Scp939Role>.OnAnyPlayerKilled` — точка и проверки как в 14.x |
| `Events/Server/ChoosingStartTeamQueue.cs` | ok_unchanged (инт.) | `GetString`+1 в неизменной части `OnRoundStarted` |
| `Events/Server/Reporting.cs` | ok_unchanged (инт.) | IL отличается только `RegisterInput(null)` до якорей |
| `Events/Server/RestartingRound.cs` | ported | Транспайлер `RoundRestart.ServerRestartRound` после `ReturnAllPoolObjects`; один раз за рестарт, без `sr` (`noShutdownMessage`) |
| `Events/Server/RoundEnd.cs` | ok_unchanged (инт.) | До логики лидирующей команды IL тот же; `ldloc.s 20`, поля `<leadingTeam>5__4`/`<newList>5__3`, `RoundEndingEventArgs`−2, `auto_round_restart_time`+7, `RpcShowRoundSummary`+1 на местах; `REMOVED` в сортировке — ложное |
| `Events/Warhead/ChangingLeverStatus.cs` | ok_unchanged (инт.) | `set_Networkenabled`−5 — та же точка после LabAPI `InteractingWarheadLever` |
| `Events/Warhead/Detonation.cs` | ported | Якорь `RpcShake` → `RpcDetonate`, место то же |
| `Fixes/BroadcastSingletonFix.cs` | ok_unchanged | Геттер тот же, фикс нужен |
| `Fixes/Fix106RegenerationWithScp244.cs` | removed | `Hypothermia.CanBeAffected` |
| `Fixes/FixEffectOrder.cs` | ok_unchanged | `ServerSetState` SAME, порядок NW не исправили |
| `Fixes/FixElevatorChamberAwake.cs` | removed | `AssignedDoors` лениво |
| `Fixes/FixPickupPreviousOwner.cs` | removed | `ServerDropAmmo` ставит `PreviousOwner` |
| `Fixes/FixScp1507DestroyingDoor.cs` | removed | `TryAttackDoor` передаёт `new Footprint(Owner)` |
| `Fixes/FootprintConstructorFix.cs` | ok_unchanged | Последний `ldnull`−4 — та же точка |
| `Fixes/KillPlayer.cs` | ok_unchanged | Сигнатура `KillPlayer(handler)` та же |
| `Fixes/NWFixDetonationTimer.cs` | ok_unchanged | Postfix перезаписывает сценарий, как в 14.x |
| `Fixes/NWFixScp096BreakingDoor.cs` | removed | `CheckDoorHit` проверяет `GetExactState() == 1` |
| `Fixes/NameTagDetailFix.cs` | ok_unchanged | Оставлен ради поведения 14.x (см. «Требует решения») |
| `Fixes/NpcServerCountFix.cs` | ok_unchanged | Якоря те же |
| `Fixes/QueryProcessorNullUserIdFix.cs` | removed | `OnDestroy` сам проверяет пустой `OutputId` |
| `Fixes/RoleChangedPatch.cs` | ok_unchanged | Тело заменяется на `ret`, как раньше |
| `Fixes/Scp3114FriendlyFireFix.cs` | ok_unchanged | Якоря те же; `BreakableWindow` → `BreakableGlass` |
| `Fixes/ThrownCustomKeycardFix.cs` | ok_unchanged | Якоря те же, ошибка NW #1625 не исправлена |
| `Fixes/TryRaycastRoomFix.cs` | ok_unchanged | Выключен ещё в 14.x |
| `Generic/AmmoDrain.cs` | ok_unchanged | Вставки в те же логические места |
| `Generic/CameraList.cs` | ported | `OnRegistered`: вставка перед первым `ret` после `set_Room` (иначе не-камеры теряли новый `set_Zone`); `OnDestroy`: метки последнего `ret` переносятся на вставку |
| `Generic/ClutterList.cs` | ok_unchanged | IL SAME |
| `Generic/CoffeeListAdd.cs` | ok_unchanged | IL SAME |
| `Generic/CommandLogging.cs` | ok_unchanged | Вставка в 0, сигнатура та же |
| `Generic/DoorList.cs` | ok_unchanged | Один `ret`, вставки корректны |
| `Generic/GeneratorList.cs` | ok_unchanged | `EmergencyGenerator` не оборачивается |
| `Generic/KeycardDetails/CustomItemNameDetailData.cs` | ported | Prefix → Postfix: в данные попадает текст после обрезки игрой до 100 символов |
| `Generic/KeycardDetails/NameTagDetailData.cs` | ported | Prefix → Postfix, то же |
| `Generic/LastTarget.cs` | ported | Только пространство имён `LastHumanTracker` |
| `Generic/LiftList.cs` | ok_unchanged | Postfix от IL не зависит |
| `Generic/LockerList.cs` | ok_unchanged | `SpawnableStructure.Start` вызывается для всех шкафов |
| `Generic/OfflineModeIds.cs` | ported | `PlayerAuthenticationManager.Start` → `OnStartClient` |
| `Generic/ParseVisionInformation.cs` | ok_unchanged | Все вызовы идут через `IsObservedBy` |
| `Generic/RoleAppearance.cs` | ok_unchanged | Поток байт для чужих ролей тот же |
| `Generic/RoomList.cs` | ok_unchanged | Вставка до нового раннего `ret` |
| `Generic/RoundTargetCount.cs` | ok_unchanged | `REMOVED` в сортировке — ложное (`Exiled.API.Features.Round`) |
| `Generic/Scp079Recontain.cs` | ok_unchanged | Последний `ret` вне try |
| `Generic/TeslaList.cs` | ok_unchanged | Postfix от IL не зависит |

Только `using`/`cref` (код патча не менялся): `DisruptorFiring`, `ChangingWearables`, `GetAmmoLimitFix`, `ServerHub330Fix`,
`ServerHubMicroHidFix`, `GetCustomAmmoLimit`, `GetCustomCategoryLimit`, `CustomPermsDetailData`.

## Стенд 11.12.2026: шкафчики PersonnelLocker

- В 15.0 у `BaseLocker` два наследника: `Locker` (обёрнут) и новый `PersonnelLocker` (не обёрнут). Камеры `PersonnelLocker` при заполнении шли в событие `FillingLocker`,
  `Chamber.Get` создавал `Chamber` с `locker == null` → NRE в `LockerChamber.SpawnItem`, `ServerFillChambers` не завершался и повторялся каждый кадр (≈8 NRE/с, шкафчики пустые).
- `Chamber.Get` возвращает `null` для камеры без обёрнутого `Locker`; транспайлер `FillingLocker` зовёт `Raise`: для таких камер событие не поднимается, предмет спавнится как в игре.

## Сборка 27344072 (13.12.2026)

- `MirrorExtensions.RpcFullNames`: `ldstr` искался по первому байту `0x72`, в RPC вертолёта он встречается в операнде → «Token … is not a valid string token», `Events.OnEnabled` падал. Теперь берётся первый `0x72`, у которого старший байт токена `0x70`.
- `MakingNoise`: перебор эффектов вынесен в `AnimatedCharacterModel.ProcessEffects`; вставка перед его вызовом, локал 0 — по-прежнему дистанция.
- Вертолёт МОГ (`Fixes/NtfHelicopterArrival`): игра запускает его `WaveManager.OnWaveAnimation` до отправки `WaveUpdateMessage` Trigger, и отмена сообщения (префикс плагина, `SpawningTeamVehicle`) его не убирала, а МОГ спускались по тросам из вертолёта. Как в 14.x: транспорт есть только при реально отправленном Trigger; без него волна ждёт ту же `AnimationDuration`, МОГ (`RoleChangeReason.Respawn`) появляются на обычных точках (`TryGetConditionalSpawnpoint` → false). `SpawningTeamVehicle` при отмене ставит `NtfHelicopterArrival.Cancelled`.
- `Respawn.PlayEffect` → `WaveManager.ServerPlayAnimation`: только сообщение клиентам больше не запускает вертолёт на сервере. Побочно волна на время анимации считается «играющей» (как у RA `wave … trigger`).

## Обёртки 15.0 из EXILED 10.0.0-beta1 (14.12.2026)

Перенесено выборочно из апстрима `v10.0.0-beta1` (c990dae72). Новые члены перечислений — только в конец: номера всех 961 прежних членов сверены отражением с DLL беты, сдвигов нет.
- `Scp953Role`: способности (Bewitch, DisguiseExpiration, Essence, FoxHunt, Grapple, Inventory, KillAssist, Polymorphic, Pounce, Slash), `MovementModule`, `AttackCooldown`, `ISpawnableScp`.
- `DamageType.Scp953Slash/Pounce/Grappled/None` и `IsScp953`; `IsScp` их учитывает. Раньше `Scp953DamageHandler` (наследник `AttackerDamageHandler`) давал `Unknown`.
- `EffectType.BarbedWire/MouseLock/Grappled/Hexed/Rappelling`.
- `Phone`/`PhoneType` (обёртка `LandlinePhone`), `EmergencyGenerator`, `Hazards.MetalGate`, `Hazards.BarbedWire`; регистрация постфиксом на `Start` (`Patches/Generic/PhoneList.cs`), уничтоженные записи вычищаются при регистрации новых (очистка на `MapGenerated` могла бы сработать после `Start`). У апстрима `EmergencyGenerator` нигде не создаётся, `BarbedWire` — пустой internal-класс, `MetalGate` — без регистрации; здесь все рабочие. Оба телефона КПП в игре называются `UNNAMED PHONE` (имени `UNNAMED PHONE BRAVO` апстрима в данных игры нет) — A/B по комнате.
- Двери: `SurfaceExterior*`, `SurfaceInteriorSingleDoor`, `GarageDoor*`, `Lcz914Up/Down`, `EzGateBSecurity/Hallway` вместо грубых `Scp914KeycardDoor`/`GateBCloset` (их ввёл сам порт 15.0, ни плагины, ни конфиги их не используют; члены оставлены). `SurfaceDoor` — запасной вариант для прочих дверей поверхности, `ElevatorMiniwave` не менялся.
- Камеры: 40 новых имён 15.0 (PT, 914, КПП C, CASSIE, Gate A/B, гараж); каждое имя сверено с данными игры. `173 STAIRS`/`173 CONT CHAMBER` по-прежнему по комнате, `GATE A ELEVATORS` — `EzGateAElevators`.
- Стёкла: `Scp127Small/Large`, `GateBSecurity/Hallway`; поверхность одна комната (`RoomType.Surface`), поэтому окна CASSIE и Gate A различаются по вложенному `RoomIdentifier` (`SZ_CASSIE_ROOM`, `SZ_GATE_A`), остальное — `GlassType.Surface`. Прочие стёкла — как раньше, по комнате.
- `LockerType.*PersonnelLocker` — только поиск по имени (`GetLockerTypeByName`): `PersonnelLocker` не оборачивается в `Locker` ни здесь, ни у апстрима.
- Не переносилось: разбиение `RoomType.Surface` (на нём стоят конфиги), прочие новые `DamageType`/`PrefabType`, перевод событий на LabAPI, `ChaosCarRole` у апстрима отсутствует.

## Сборка 27538155, public-beta-2 (21.12.2026)

- В `MapGeneration.RoomName` игра вставила `Hcz953 = 45`: `SzGateA/SzGateB/SzCassie/SzGarage` сдвинулись на +1. Значения вшиты в IL — EXILED и плагины с этими константами пересобраны против новой сборки.
- Новая комната — камера SCP-953 (префаб `HCZ_953`): `RoomType.Hcz953` в конец, `IsScp` её учитывает. Новый лифт `ElevatorGroup.Scp953` (19) → `ElevatorType.Scp953` в конец. Имена табличек дверей не изменились.
- `HelicopterSequenceAnimator.ServerSetArriving(bool)` → `(bool targetState, bool force)`: без `force` повторный вызов с тем же состоянием ничего не делает. `NtfHelicopterArrival.Arrive` зовёт `(true, true)`, как теперь сама игра в `NtfWaveAnimation.OnWaveTriggered`. Событие `WaveManager.OnWaveAnimation` переименовано в `OnWaveAnimationStart` (в EXILED не используется).
- Двери комнаты 953 (сверено на стенде по координатам и правам): две верхние `Keycard BreakableDoor` без таблички (обе `ContainmentLevelTwo`) — `DoorType.Hcz953Lab`; нижняя (y −6,2) — с табличкой игры `096`, как у двери SCP-096, поэтому без правки EXILED относил её к `Scp096` → в `Hcz953` она `Hcz953Chamber`. Двери лифта 953 названы `Cargo Elevator Door` и попадали в `ElevatorServerRoom` → `ElevatorScp953` по `ElevatorGroup.Scp953`. Префаб `ElevatorChamber953` → `PrefabType.ElevatorChamber953`. Все члены — в конец перечислений.
- Не правлено (игра): табличка `096` у двух дверей — в `DoorNametagExtension.NamedDoors` останется одна из них, ванильные RA-команды по имени `096` и `Door.Get("096")` могут взять дверь камеры 953. NRE `ProgressiveCulling.CullableStructure.TryGetSector` (новый метод сборки) на объектах с `IRoomObject` без `OriginalRoom` — по одному разу на объект после спавна плагинами; на сервере отсечение не используется.
- Транспайлеры на изменённых методах (`UpdateCountdown`, `Scp2176Projectile.ServerShatter`, `ChargeFireModeModule.ServerExplode`, `Scp079BlackoutZoneAbility.ServerProcessCmd`) сверены по IL: изменения игры (проверка `RoomLightController.PreventBlackouts`, условие `DecontaminationOverride`) лежат вне их точек привязки.

## Скиннинг трупов на сервере (22.12.2026)
- 15.0 ставит моделям трупов `SkinnedMeshRenderer.updateWhenOffscreen = true` (`AutoHumanRagdoll.CreateNewFromSourceModel`, в 14.x не было), и сервер без графики каждый кадр считает скиннинг. `Fixes/RagdollSkinningFix` снимает флаг у созданного сервером трупа (шаблоны создаются до загрузки EXILED, поэтому патчится `ServerInstantiateSelf`).
- Стенд 7791, фаза `UpdateAllSkinnedMeshes`: 12 трупов — 4,88 → 0,15 мс, 24 трупа без патча — 9,27 мс. Убрать, когда исправят в игре.
