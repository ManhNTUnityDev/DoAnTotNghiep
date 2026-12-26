import os, sys
sys.path.insert(0, os.path.dirname(__file__))
from drawio_lib import DrawIOCanvas

OUT = "docs/diagrams"


def render_fig3_1():
    c = DrawIOCanvas(1680, 1280)

    # Top Container: GameLifetimeScope (VContainer Dependency Injection)
    c.group_box(210, 30, 1260, 580, "GameLifetimeScope (VContainer Dependency Injection)", title_size=18)

    # Left inside container: SpawnManager
    c.box(260, 240, 330, 92, [
        ("SpawnManager", 17, True, False),
        ("(IStartable)", 15, False, True),
    ])

    # Right inside container: 5 registered services
    svc_x = 960
    svc_w = 460
    c.box(svc_x, 82, svc_w, 82, [
        ("IInputService / IJoystickInput", 15, True, False),
    ])
    c.box(svc_x, 184, svc_w, 82, [
        ("CharacterFactory & BrainFactory", 15, True, False),
    ])
    c.box(svc_x, 286, svc_w, 82, [
        ("ITeamRoster  →  TeamRoster", 15, True, False),
    ])
    c.box(svc_x, 388, svc_w, 82, [
        ("ICaptureService  →  JailService", 15, True, False),
    ])
    c.box(svc_x, 490, svc_w, 86, [
        ("MatchController", 15, True, False),
        ("(IStartable, ITickable)", 14, False, True),
    ])

    # Internal arrow SpawnManager -> CharacterFactory & BrainFactory
    c.polyline_arrow([(590, 286), (775, 286), (775, 225), (960, 225)],
                     label="1. Khởi tạo 4 Chaser +\n4 Runner", label_pos=(775, 286), label_size=13)

    # Middle row: 3 consumer subsystems + 2 direct container-to-body buses on right
    c.box(40, 815, 310, 130, [
        ("PlayerBrain", 16, True, False),
        ("(Đọc Joystick & Camera)", 14, False, False),
    ])
    c.box(410, 800, 370, 160, [
        ("AIBrain", 16, True, False),
        ("(ChaserAIBrain / RunnerAIBrain", 14, False, False),
        ("hoặc ChaserFsmBrain /", 14, False, False),
        ("RunnerFsmBrain)", 14, False, False),
    ], border_width=2.6)
    c.box(840, 815, 330, 130, [
        ("MatchHudView /", 15, True, False),
        ("MatchSetupView /", 15, True, False),
        ("MatchEndView", 15, True, False),
    ])

    # Bottom: 8 Character (Body)
    c.box(560, 1105, 560, 135, [
        ("8 Thực thể Character (Body)", 17, True, False),
        ("(CharacterMovement + CharacterAbilities)", 15, False, False),
    ], border_width=2.6)

    # Orthogonal arrows from Container -> Middle Row
    c.polyline_arrow([(340, 610), (340, 665), (195, 665), (195, 815)],
                     label="2a. Gắn cho 1 nhân vật\nngười chơi", label_pos=(195, 735), label_size=13)
    c.polyline_arrow([(595, 610), (595, 800)],
                     label="2b. Gắn cho 7 nhân vật NPC\n(Chọn BT / FSM qua BrainFactory)", label_pos=(595, 710), label_size=13)
    c.polyline_arrow([(1005, 610), (1005, 815)],
                     label="Cập nhật đồng hồ,\nsố Runner, kết quả", label_pos=(1005, 715), label_size=13)

    # Right orthogonal buses directly from Container -> Body
    c.polyline_arrow([(1290, 610), (1290, 1150), (1120, 1150)],
                     label="Instantiate Prefab + Đăng ký\nRoster + Cấu hình\nGun(ICaptureService)", label_pos=(1290, 865), label_size=13)
    c.polyline_arrow([(1440, 610), (1440, 665), (1545, 665), (1545, 1195), (1120, 1195)],
                     label="Điều phối giai đoạn trận đấu\n(HeadStart → Playing\n→ Ended)", label_pos=(1545, 865), label_size=13)

    # Middle Row -> Bottom Body
    c.polyline_arrow([(195, 945), (195, 1172), (560, 1172)],
                     label="Move(dir) / UseAbility()", label_pos=(330, 1172), label_size=13)
    c.polyline_arrow([(595, 960), (595, 1050), (760, 1050), (760, 1105)],
                     label="MoveTo(dest) / UseAbility()", label_pos=(690, 1020), label_size=13)

    c.save(os.path.join(OUT, "fig3_1_system_architecture_vcontainer.png"))


def render_fig3_2():
    c = DrawIOCanvas(1960, 1380)

    # 1. CharacterBrain (top center)
    c.uml_class(825, 25, 310,
                [("«abstract»", 13, False, True), ("CharacterBrain", 16, True, False)],
                [("+Character Character", 13, False, False)],
                [("+Initialize(Character)", 13, False, False)])

    # 2. AIBrain
    c.uml_class(775, 215, 410,
                [("«abstract»", 13, False, True), ("AIBrain", 16, True, False)],
                [
                    ("+Blackboard Blackboard", 13, False, False),
                    ("+BrainKind Kind", 13, False, True),
                    ("+DecisionStats Stats", 13, False, False),
                    ("-Sensor sensor", 13, False, False),
                    ("-float tickInterval", 13, False, False),
                    ("-float accum", 13, False, False),
                ],
                [
                    ("+Initialize(Character, ITeamRoster, AIConfig)", 13, False, False),
                    ("-Update()", 13, False, False),
                    ("+TickForTests()", 13, False, False),
                    ("#OnBuild()", 13, False, True),
                    ("#Decide(Blackboard)", 13, False, True),
                ])

    # Inheritance: AIBrain -> CharacterBrain
    c.polyline_arrow([(980, 215), (980, 146)], head="hollow", head_len=14, head_w=9)

    # 3. BehaviourTreeBrain (left) & FsmBrain (right)
    bt_box = c.uml_class(310, 560, 380,
                         [("«abstract»", 13, False, True), ("BehaviourTreeBrain", 16, True, False)],
                         [
                             ("+Node Root", 13, False, False),
                             ("+BrainKind Kind = BehaviourTree", 13, False, False),
                         ],
                         [
                             ("#BuildTree() : Node", 13, False, True),
                             ("#OnBuild()", 13, False, False),
                             ("#Decide(Blackboard)", 13, False, False),
                         ])

    fsm_box = c.uml_class(1290, 560, 380,
                          [("«abstract»", 13, False, True), ("FsmBrain", 16, True, False)],
                          [
                              ("+StateMachine Machine", 13, False, False),
                              ("+BrainKind Kind = Fsm", 13, False, False),
                          ],
                          [
                              ("#BuildMachine() : StateMachine", 13, False, True),
                              ("#OnBuild()", 13, False, False),
                              ("#Decide(Blackboard)", 13, False, False),
                          ])

    # Inheritance bus: BehaviourTreeBrain & FsmBrain -> AIBrain
    ai_bottom = 215 + 300  # compute exact bottom
    # Re-check exact height of AIBrain: h_hdr=46, h_fld=6*18+14=122, h_mth=5*18+14=104 => 272 -> bottom = 487
    y_ai_bus = 522
    c.polyline_arrow([(500, 560), (500, y_ai_bus), (980, y_ai_bus), (980, 487)], head="hollow", head_len=14, head_w=9)
    c.polyline_arrow([(1480, 560), (1480, y_ai_bus), (980, y_ai_bus), (980, 487)], head="hollow", head_len=14, head_w=9)

    # 4. Concrete Brains + Node
    c.uml_class(30, 860, 340,
                [("ChaserAIBrain", 15, True, False)],
                [],
                [
                    ("#BuildTree() : Node", 13, False, False),
                    ("#Decide(Blackboard)", 13, False, False),
                    ("-SearchBranch(Blackboard) : NodeStatus", 13, False, False),
                ])

    c.uml_class(400, 860, 360,
                [("RunnerAIBrain", 15, True, False)],
                [("+bool IsClone", 13, False, False)],
                [
                    ("+ConfigureAsClone(Vector3, float)", 13, False, False),
                    ("#BuildTree() : Node", 13, False, False),
                    ("-CanHide(Blackboard) : bool", 13, False, False),
                    ("-HideInCover(Blackboard) : NodeStatus", 13, False, False),
                ])

    node_box = c.uml_class(805, 860, 340,
                           [("«abstract»", 13, False, True), ("Node", 16, True, False)],
                           [("+IReadOnlyList<Node> Children", 13, False, False)],
                           [("+Tick(Blackboard) : NodeStatus", 13, False, True)])

    c.uml_class(1190, 860, 350,
                [("ChaserFsmBrain", 15, True, False)],
                [],
                [("#BuildMachine() : StateMachine", 13, False, False)])

    c.uml_class(1570, 860, 360,
                [("RunnerFsmBrain", 15, True, False)],
                [("+bool IsClone", 13, False, False)],
                [
                    ("+ConfigureAsClone(Vector3, float)", 13, False, False),
                    ("#BuildMachine() : StateMachine", 13, False, False),
                ])

    bt_bottom = bt_box[1] + bt_box[3]
    fsm_bottom = fsm_box[1] + fsm_box[3]
    y_sub_bus = 815

    # ChaserAIBrain & RunnerAIBrain -> BehaviourTreeBrain
    c.polyline_arrow([(200, 860), (200, y_sub_bus), (500, y_sub_bus), (500, bt_bottom)], head="hollow", head_len=14, head_w=9)
    c.polyline_arrow([(580, 860), (580, y_sub_bus), (500, y_sub_bus), (500, bt_bottom)], head="hollow", head_len=14, head_w=9)

    # ChaserFsmBrain & RunnerFsmBrain -> FsmBrain
    c.polyline_arrow([(1365, 860), (1365, y_sub_bus), (1480, y_sub_bus), (1480, fsm_bottom)], head="hollow", head_len=14, head_w=9)
    c.polyline_arrow([(1750, 860), (1750, y_sub_bus), (1480, y_sub_bus), (1480, fsm_bottom)], head="hollow", head_len=14, head_w=9)

    # Association: BehaviourTreeBrain -> Node ("sở hữu Root")
    c.polyline_arrow([(690, 680), (975, 680), (975, 860)], head="solid",
                     label="sở hữu Root", label_pos=(865, 680), label_size=13)

    # 5. Four concrete BT Nodes at bottom
    c.uml_class(220, 1170, 320,
                [("Selector", 15, True, False)],
                [("-Node[] children", 13, False, False)],
                [("+Tick(Blackboard) : NodeStatus", 13, False, False)])
    c.uml_class(580, 1170, 320,
                [("Sequence", 15, True, False)],
                [("-Node[] children", 13, False, False)],
                [("+Tick(Blackboard) : NodeStatus", 13, False, False)])
    c.uml_class(940, 1170, 380,
                [("ConditionNode", 15, True, False)],
                [("-Func<Blackboard, bool> predicate", 13, False, False)],
                [("+Tick(Blackboard) : NodeStatus", 13, False, False)])
    c.uml_class(1360, 1170, 420,
                [("ActionNode", 15, True, False)],
                [("-Func<Blackboard, NodeStatus> action", 13, False, False)],
                [("+Tick(Blackboard) : NodeStatus", 13, False, False)])

    node_bottom = node_box[1] + node_box[3]
    y_node_bus = 1108
    for cx in (380, 740, 1130, 1570):
        c.polyline_arrow([(cx, 1170), (cx, y_node_bus), (975, y_node_bus), (975, node_bottom)],
                         head="hollow", head_len=14, head_w=9)

    c.save(os.path.join(OUT, "fig3_2_ai_class_diagram.png"))


def render_fig3_3():
    c = DrawIOCanvas(1840, 960)

    # Root Selector
    c.box(720, 25, 400, 96, [
        ("Selector (Root)", 17, True, False),
        ("Duyệt ưu tiên từ trái sang phải mỗi 0,125s", 14, False, True),
    ])

    # Level 2
    c.box(140, 240, 310, 84, [
        ("Sequence (Nhánh 1: Tấn công)", 15, True, False),
    ])
    c.box(680, 240, 310, 84, [
        ("Sequence (Nhánh 2: Rượt đuổi)", 15, True, False),
    ])
    c.box(1065, 215, 360, 305, [
        ("ActionNode: SearchBranch", 15, True, False),
        ("(Nhánh 3: Lùng sục)", 14, True, False),
        ("- Nếu vừa mất dấu (ChaserHadTarget", 13, False, False),
        ("  && Destination ≠ null): Sinh 4 điểm", 13, False, False),
        ("  quét quanh Destination (bán kính 4m),", 13, False, False),
        ("  đi tới vị trí cuối.", 13, False, False),
        ("- Trong vòng 6,0s: gọi SearchStep", 13, False, False),
        ("  tuần tự qua 4 điểm → Running.", 13, False, False),
        ("- Khi hết 6s hoặc quét hết → Failure.", 13, False, False),
    ], align="left", pad_x=16, line_gap=4)

    c.box(1465, 245, 345, 240, [
        ("ActionNode: AIActions.Wander", 15, True, False),
        ("(Nhánh 4: Mặc định)", 14, True, False),
        ("- ActiveBehaviour = Wander", 13, False, False),
        ("- Lấy mẫu điểm mới trên NavMesh", 13, False, False),
        ("  (bán kính 6m, quạt ±95°)", 13, False, False),
        ("- MoveTo(Destination) → Running", 13, False, False),
    ], align="left", pad_x=16, line_gap=5)

    y_b1 = 165
    c.polyline_arrow([(920, 121), (920, y_b1), (295, y_b1), (295, 240)], label="Ưu tiên 1", label_pos=(295, 198))
    c.polyline_arrow([(920, 121), (920, y_b1), (835, y_b1), (835, 240)], label="Ưu tiên 2", label_pos=(835, 198))
    c.polyline_arrow([(920, 121), (920, y_b1), (1245, y_b1), (1245, 215)], label="Ưu tiên 3", label_pos=(1245, 188))
    c.polyline_arrow([(920, 121), (920, y_b1), (1637, y_b1), (1637, 245)], label="Ưu tiên 4 (Fallback)", label_pos=(1637, 198))

    # Level 3 under Branch 1 & Branch 2
    c.box(30, 620, 260, 175, [
        ("ConditionNode: CanShoot", 14, True, False),
        ("CurrentTarget ≠ null", 13, False, False),
        ("&& PlanarDist ≤ ShootRange (6m)", 13, False, False),
        ("&& Self.IsAbilityReady(0)", 13, False, False),
    ], line_gap=5)

    c.box(320, 600, 295, 235, [
        ("ActionNode: AimAndShoot", 14, True, False),
        ("- ActiveBehaviour = Shoot", 13, False, False),
        ("- Lưu bb.Destination = targetPos", 13, False, False),
        ("- MoveTo(targetPos)", 13, False, False),
        ("- UseAbility(0, dirToTarget)", 13, False, False),
        ("  → Running", 13, False, False),
    ], align="left", pad_x=16, line_gap=5)

    c.box(655, 645, 245, 120, [
        ("ConditionNode: HasTarget", 14, True, False),
        ("CurrentTarget ≠ null", 13, False, False),
    ], line_gap=5)

    c.box(930, 600, 325, 245, [
        ("ActionNode: ChaseTarget", 14, True, False),
        ("- ActiveBehaviour = Chase", 13, False, False),
        ("- Lưu bb.Destination = targetPos", 13, False, False),
        ("- Nếu IsAbilityReady(1) →", 13, False, False),
        ("  UseAbility(1) (SpeedBoost)", 13, False, False),
        ("- MoveTo(targetPos) → Running", 13, False, False),
    ], align="left", pad_x=16, line_gap=5)

    y_b2 = 562
    c.polyline_arrow([(295, 324), (295, y_b2), (160, y_b2), (160, 620)])
    c.polyline_arrow([(295, 324), (295, y_b2), (467, y_b2), (467, 600)])

    c.polyline_arrow([(835, 324), (835, y_b2), (777, y_b2), (777, 645)])
    c.polyline_arrow([(835, 324), (835, y_b2), (1092, y_b2), (1092, 600)])

    c.save(os.path.join(OUT, "fig3_3_chaser_behavior_tree.png"))


def render_fig3_4():
    c = DrawIOCanvas(1280, 1420)

    # Root Selector
    c.box(440, 25, 400, 96, [
        ("Selector (Root)", 17, True, False),
        ("Duyệt ưu tiên từ trái sang phải mỗi 0,125s", 14, False, True),
    ])

    # Level 2
    c.box(170, 230, 360, 88, [
        ("Sequence (Nhánh 1: Xử lý mối đe dọa)", 15, True, False),
    ])
    c.box(770, 215, 430, 165, [
        ("ActionNode: AIActions.Wander", 15, True, False),
        ("(Nhánh 2: Mặc định)", 14, True, False),
        ("- ActiveBehaviour = Wander", 13, False, False),
        ("- Đi dạo có định hướng trên NavMesh → Running", 13, False, False),
    ], align="left", pad_x=18, line_gap=5)

    y1 = 165
    c.polyline_arrow([(640, 121), (640, y1), (350, y1), (350, 230)],
                     label="Ưu tiên 1 (Có đe dọa)", label_pos=(350, 196))
    c.polyline_arrow([(640, 121), (640, y1), (985, y1), (985, 215)],
                     label="Ưu tiên 2 (An toàn)", label_pos=(985, 190))

    # Level 3 under Sequence 1
    c.box(40, 440, 355, 185, [
        ("ConditionNode: ThreatNear", 15, True, False),
        ("Kiểm tra NearestThreat (Hysteresis):", 13, False, False),
        ("- Vào trạng thái trốn khi d ≤ 9,0m", 13, False, False),
        ("- Thoát trốn khi d > 12,15m (1,35×)", 13, False, False),
    ], align="left", pad_x=16, line_gap=5)

    c.box(515, 485, 370, 92, [
        ("Selector lồng (Chọn cách thoát thân)", 15, True, False),
    ])

    y2 = 385
    c.polyline_arrow([(350, 318), (350, y2), (217, y2), (217, 440)])
    c.polyline_arrow([(350, 318), (350, y2), (700, y2), (700, 485)])

    # Level 4 under Nested Selector
    c.box(245, 765, 350, 84, [
        ("Sequence (Ưu tiên 1.1: Ẩn nấp)", 15, True, False),
    ])
    c.box(760, 725, 470, 275, [
        ("ActionNode: EscapeAndFlee", 15, True, False),
        ("(Ưu tiên 1.2: Chạy trốn)", 14, True, False),
        ("- ActiveBehaviour = Flee", 13, False, False),
        ("- Nếu !IsClone: tự bật SpeedBoost (Slot 0)", 13, False, False),
        ("  & Decoy (Slot 1)", 13, False, False),
        ("- Quét 7 góc (0°, ±40°, ±80°, ±120° + CloneBias)", 13, False, False),
        ("- MoveTo(bestFleePoint) → Running", 13, False, False),
    ], align="left", pad_x=16, line_gap=5)

    y3 = 655
    c.polyline_arrow([(700, 577), (700, y3), (420, y3), (420, 765)],
                     label="Ưu tiên 1.1", label_pos=(420, 710))
    c.polyline_arrow([(700, 577), (700, y3), (995, y3), (995, 725)],
                     label="Ưu tiên 1.2 (Fallback)", label_pos=(995, 690))

    # Level 5 under Hide Sequence
    c.box(40, 1105, 430, 260, [
        ("ConditionNode: CanHide", 15, True, False),
        ("- Nếu IsClone == true → trả về Failure", 13, False, False),
        ("- Quét 12 hướng bán kính 10m", 13, False, False),
        ("  (TryFindCoverPoint)", 13, False, False),
        ("- Nếu tìm thấy điểm khuất LOS Chaser:", 13, False, False),
        ("  Lưu vào bb.CoverPoint & trả về Success", 13, False, False),
    ], align="left", pad_x=16, line_gap=5)

    c.box(520, 1130, 430, 210, [
        ("ActionNode: HideInCover", 15, True, False),
        ("- ActiveBehaviour = Hide", 13, False, False),
        ("- Nếu SpeedBoost (Ability 0) sẵn sàng → kích hoạt", 13, False, False),
        ("- MoveTo(bb.CoverPoint.Value) → Running", 13, False, False),
    ], align="left", pad_x=16, line_gap=6)

    y4 = 1045
    c.polyline_arrow([(420, 849), (420, y4), (255, y4), (255, 1105)])
    c.polyline_arrow([(420, 849), (420, y4), (735, y4), (735, 1130)])

    c.save(os.path.join(OUT, "fig3_4_runner_behavior_tree.png"))


def render_fig3_5():
    # Two clean side-by-side FSM panels with pure orthogonal straight-line transitions
    c = DrawIOCanvas(1900, 900)

    # ---- Panel (a) Left: ChaserFsmBrain (4 States, 11 Transitions) ----
    c.group_box(25, 25, 1070, 850, "(a) ChaserFsmBrain (4 Trạng thái, 11 Chuyển tiếp)", title_size=17)

    # 2x2 grid of states with generous spacing for non-overlapping orthogonal lanes
    # Top-Left: Wander | Top-Right: Shoot
    # Bot-Left: Chase  | Bot-Right: SearchState
    c.circle(275, 200, (92, 56), [("Wander", 16, True, False), ("(Khởi đầu)", 13, False, True)])
    c.circle(810, 200, (76, 54), [("Shoot", 16, True, False)])
    c.circle(275, 650, (76, 54), [("Chase", 16, True, False)])
    c.circle(810, 650, (132, 72), [
        ("SearchState", 16, True, False),
        ("(Giữ riêng: lastSeen,", 12, False, False),
        ("points, startedAt, index)", 12, False, False),
    ])

    # 1. Wander -> Shoot (top)
    c.polyline_arrow([(367, 180), (734, 180)], label="1. CanShoot", label_pos=(550, 165), label_size=13)
    # 8. Shoot -> Wander (below 1)
    c.polyline_arrow([(734, 220), (367, 220)], label="8. NoTarget", label_pos=(550, 236), label_size=13)

    # 2. Wander -> Chase (left vertical)
    c.polyline_arrow([(240, 256), (240, 596)], label="2. ChaseNotShoot", label_pos=(155, 425), label_size=13)
    # 5. Chase -> Wander (right of 2)
    c.polyline_arrow([(310, 596), (310, 256)], label="5. NoTarget", label_pos=(375, 425), label_size=13)

    # 3. Chase -> Shoot (inner orthogonal stair up-right)
    c.polyline_arrow([(345, 628), (520, 628), (520, 315), (765, 315), (765, 246)],
                     label="3. CanShoot", label_pos=(520, 345), label_size=13)
    # 6. Shoot -> Chase (inner orthogonal stair down-left)
    c.polyline_arrow([(740, 224), (620, 224), (620, 560), (332, 560), (332, 614)],
                     label="6. ChaseNotShoot", label_pos=(620, 505), label_size=13)

    # 4. Chase -> SearchState (bottom horizontal upper)
    c.polyline_arrow([(351, 650), (678, 650)], label="4. CanStartSearch", label_pos=(515, 634), label_size=13)
    # 10. SearchState -> Chase (bottom horizontal lower)
    c.polyline_arrow([(692, 684), (334, 684)], label="10. ChaseNotShoot", label_pos=(515, 704), label_size=13)

    # 7. Shoot -> SearchState (vertical left of right col)
    c.polyline_arrow([(800, 254), (800, 578)], label="7. CanStartSearch", label_pos=(730, 425), label_size=13)
    # 9. SearchState -> Shoot (vertical right of 7)
    c.polyline_arrow([(865, 578), (865, 254)], label="9. CanShoot", label_pos=(930, 425), label_size=13)

    # 11. SearchState -> Wander (outer right -> top border route)
    c.polyline_arrow([(942, 650), (1035, 650), (1035, 95), (275, 95), (275, 144)],
                     label="11. search.IsOver", label_pos=(660, 95), label_size=13)

    # ---- Panel (b) Right: RunnerFsmBrain (3 States, 6 Transitions) ----
    c.group_box(1125, 25, 750, 850, "(b) RunnerFsmBrain (3 Trạng thái, 6 Chuyển tiếp)", title_size=17)

    c.circle(1500, 175, (96, 56), [("Wander", 16, True, False), ("(Khởi đầu)", 13, False, True)])
    c.circle(1500, 455, (118, 68), [
        ("HideState", 16, True, False),
        ("(Giữ riêng:", 13, False, False),
        ("point, hasPoint)", 13, False, False),
    ])
    c.circle(1500, 745, (78, 54), [("Flee", 16, True, False)])

    # 1. Wander -> HideState (inner left)
    c.polyline_arrow([(1465, 231), (1465, 387)], label="1. hide.HasCover", label_pos=(1385, 308), label_size=13)
    # 6. HideState -> Wander (inner right)
    c.polyline_arrow([(1535, 387), (1535, 231)], label="6. NoThreat", label_pos=(1600, 308), label_size=13)

    # 5. HideState -> Flee (inner left)
    c.polyline_arrow([(1465, 523), (1465, 691)], label="5. hide.LostCover", label_pos=(1385, 608), label_size=13)
    # 3. Flee -> HideState (inner right)
    c.polyline_arrow([(1535, 691), (1535, 523)], label="3. hide.HasCover", label_pos=(1615, 608), label_size=13)

    # 2. Wander -> Flee (outer left orthogonal)
    c.polyline_arrow([(1404, 175), (1210, 175), (1210, 745), (1422, 745)],
                     label="2. ThreatNear", label_pos=(1210, 455), label_size=13)
    # 4. Flee -> Wander (outer right orthogonal)
    c.polyline_arrow([(1578, 745), (1790, 745), (1790, 175), (1596, 175)],
                     label="4. NoThreat", label_pos=(1790, 455), label_size=13)

    c.save(os.path.join(OUT, "fig3_5_chaser_runner_fsm.png"))


if __name__ == "__main__":
    render_fig3_1()
    render_fig3_2()
    render_fig3_3()
    render_fig3_4()
    render_fig3_5()
