import os, sys
sys.path.insert(0, os.path.dirname(__file__))
from drawio_lib import DrawIOCanvas

OUT = "docs/diagrams"


def render_figA_1():
    c = DrawIOCanvas(1120, 1520)

    # Start Decision Diamond
    c.diamond(560, 105, 340, 145, [
        ("Lệnh gửi tới", 15, True, False),
        ("CharacterMovement", 15, True, False),
    ])

    # Left branch: Mode.Agent
    c.box(160, 260, 320, 82, [
        ("Chế độ Mode.Agent", 15, True, False),
        ("(AIBrain gọi MoveTo)", 14, False, False),
    ])

    c.diamond(320, 470, 340, 145, [
        ("Đích mới lệch > 0,15m", 14, True, False),
        ("so với đích cũ?", 14, True, False),
    ])

    c.box(55, 640, 260, 68, [
        ("agent.SetDestination(dest)", 14, False, False),
    ])

    c.diamond(320, 845, 360, 155, [
        ("ShouldStopAtDestination?", 14, True, False),
        ("(!pathPending &&", 13, False, False),
        ("remaining ≤ stoppingDist)", 13, False, False),
    ])

    c.box(45, 1020, 280, 74, [
        ("Trích xuất hướng từ", 14, False, False),
        ("agent.desiredVelocity", 14, True, False),
    ])

    # Right branch: Mode.Direction
    c.box(740, 1015, 330, 86, [
        ("Chế độ Mode.Direction", 15, True, False),
        ("(PlayerBrain gọi SetMoveDirection)", 14, False, False),
    ])

    # Converging pipeline at bottom
    c.box(340, 1155, 440, 96, [
        ("Làm mượt hướng lái bằng nội suy cầu", 14, True, False),
        ("SmoothDirection: Vector3.Slerp (rate = 16)", 14, False, False),
    ])
    c.box(340, 1285, 440, 92, [
        ("Xoay thân nhân vật mượt trên mặt phẳng XZ", 14, True, False),
        ("ComputeNextRotation: RotateTowards (540°/s)", 14, False, False),
    ])
    c.box(300, 1410, 520, 96, [
        ("Dịch chuyển vật lý thống nhất:", 14, True, False),
        ("controller.Move((dir * BaseSpeed * Mult + Gravity) * dt)", 13, False, False),
        ("& Đồng bộ ngược: agent.nextPosition = transform.position", 13, False, False),
    ], border_width=2.6)

    # Arrows
    # Top diamond -> Left (MoveTo) & Right (SetMoveDirection)
    c.polyline_arrow([(390, 105), (320, 105), (320, 260)],
                     label="MoveTo(dest)", label_pos=(320, 195), label_size=13)
    c.polyline_arrow([(730, 105), (905, 105), (905, 1015)],
                     label="SetMoveDirection(dir)", label_pos=(905, 525), label_size=13)

    # Mode.Agent -> Diamond 1
    c.polyline_arrow([(320, 342), (320, 398)])

    # Diamond 1 -> Có (left) / Không (right bypass)
    c.polyline_arrow([(150, 470), (120, 470), (120, 640)],
                     label="Có", label_pos=(120, 565), label_size=13)
    c.polyline_arrow([(490, 470), (545, 470), (545, 735), (320, 735), (320, 768)],
                     label="Không (Giữ path cũ)", label_pos=(545, 610), label_size=13)
    c.polyline_arrow([(185, 708), (185, 735), (320, 735), (320, 768)])

    # Diamond 2 -> Chưa tới đích (left) / Đã tới đích (center straight)
    c.polyline_arrow([(140, 845), (140, 1020)],
                     label="Chưa tới đích", label_pos=(140, 948), label_size=13)
    c.polyline_arrow([(320, 923), (320, 960), (560, 960), (560, 1155)],
                     label="Đã tới đích\n(dir = Vector3.zero)", label_pos=(560, 1055), label_size=13)

    # Left & Right -> SmoothDirection
    c.polyline_arrow([(185, 1094), (185, 1203), (340, 1203)])
    c.polyline_arrow([(905, 1101), (905, 1203), (780, 1203)])

    # Vertical bottom pipeline
    c.polyline_arrow([(560, 1251), (560, 1285)])
    c.polyline_arrow([(560, 1377), (560, 1410)])

    c.save(os.path.join(OUT, "figA_1_hybrid_movement_flow.png"))


def render_figA_2():
    c = DrawIOCanvas(1760, 820)

    actors = [
        ("Người chơi\n(Đa điểm)", 150),
        ("CameraLookTouchPad", 460),
        ("SimpleFollowCamera", 770),
        ("InputSystemService /\nJoystick", 1080),
        ("PlayerBrain", 1365),
        ("Character\n(Body)", 1620),
    ]
    top_y = 25
    bot_y = 730
    box_w = 215
    box_h = 64

    # Lifelines first (dashed vertical)
    for _, ax in actors:
        c.dashed_line(ax, top_y + box_h, ax, bot_y, width=1.4, dash=7, gap=6)

    # Top & bottom actor boxes
    for name, ax in actors:
        lines = [(l, 14, True, False) for l in name.split("\n")]
        c.box(ax - box_w / 2, top_y, box_w, box_h, lines)
        c.box(ax - box_w / 2, bot_y, box_w, box_h, lines)

    # Messages (clean horizontal straight arrows + self-loops with white-backed labels)
    # 1. Player -> CameraLookTouchPad
    c.polyline_arrow([(150, 145), (460, 145)], head="solid")
    c.edge_label(305, 126, "Ngón phải vuốt vùng CamInput (OnDrag)", size=13)

    # 2. Self-loop on CameraLookTouchPad
    c.self_loop_arrow(460, 195, loop_w=52, loop_h=30)
    c.edge_label(470, 178, "Khóa activePointerId & Chuẩn hóa theo Screen.dpi (160 DPI)", size=13)

    # 3. SimpleFollowCamera -> CameraLookTouchPad
    c.polyline_arrow([(770, 285), (460, 285)], head="solid")
    c.edge_label(615, 266, "ConsumeLookDelta() trong LateUpdate()", size=13)

    # 4. Self-loop on SimpleFollowCamera (StepOrbitAngles)
    c.self_loop_arrow(770, 335, loop_w=52, loop_h=30)
    c.edge_label(785, 318, "StepOrbitAngles(yaw, pitch trong [-10°, 65°])", size=13)

    # 5. Self-loop on SimpleFollowCamera (SphereCast)
    c.self_loop_arrow(770, 415, loop_w=52, loop_h=30)
    c.edge_label(790, 398, "Physics.SphereCast kéo gần camera nếu vướng tường", size=13)

    # 6. Player -> InputSystemService
    c.polyline_arrow([(150, 495), (1080, 495)], head="solid")
    c.edge_label(615, 476, "Ngón trái đẩy Joystick (MoveAxis)", size=13)

    # 7. PlayerBrain -> InputSystemService
    c.polyline_arrow([(1365, 545), (1080, 545)], head="solid")
    c.edge_label(1222, 526, "Đọc MoveAxis (ax, ay)", size=13)

    # 8. PlayerBrain -> SimpleFollowCamera
    c.polyline_arrow([(1365, 595), (770, 595)], head="solid")
    c.edge_label(1067, 576, "Đọc cameraTransform.forward & right", size=13)

    # 9. Self-loop on PlayerBrain
    c.self_loop_arrow(1365, 635, loop_w=52, loop_h=28)
    c.edge_label(1340, 619, "ToCameraRelativeMove(axis, cam) chiếu xuống mặt phẳng XZ", size=13)

    # 10. PlayerBrain -> Character
    c.polyline_arrow([(1365, 700), (1620, 700)], head="solid")
    c.edge_label(1492, 681, "Character.Move(worldMoveDirection)", size=13)

    c.save(os.path.join(OUT, "figA_2_orbit_camera_interaction.png"))


def render_figA_3():
    c = DrawIOCanvas(1780, 460)

    # Left to right pipeline
    c.box(30, 175, 250, 110, [
        ("Gun.Use(self, aim)", 15, True, False),
        ("(Cooldown = 2,8s)", 14, False, False),
    ])
    c.box(465, 165, 310, 130, [
        ("EggProjectile", 16, True, False),
        ("(Speed = 14,5 m/s,", 14, False, False),
        ("Range = 6m)", 14, False, False),
    ])
    c.box(955, 165, 295, 130, [
        ("Physics.SphereCastAll", 15, True, False),
        ("(Radius = 0,14m dọc", 14, False, False),
        ("bước nhảy)", 14, False, False),
    ])

    # 3 outcomes on right
    c.box(1445, 35, 305, 110, [
        ("JailService.Capture(target)", 15, True, False),
        ("Dựng lồng Cage & Hủy trứng", 14, False, False),
    ], border_width=2.4)
    c.box(1445, 175, 305, 110, [
        ("DecoyLure.Dismiss()", 15, True, False),
        ("Xóa phân thân & Hủy trứng", 14, False, False),
    ])
    c.box(1445, 325, 305, 92, [
        ("Destroy(gameObject)", 15, True, False),
    ])

    # Straight horizontal arrows
    c.polyline_arrow([(280, 230), (465, 230)],
                     label="Instantiate tại Muzzle\n(cao 0,6m, tiến 0,6m)", label_pos=(372, 192), label_size=13)
    c.polyline_arrow([(775, 230), (955, 230)],
                     label="Mỗi frame:\nStep(dt)", label_pos=(865, 192), label_size=13)

    # Orthogonal 3-way split from SphereCastAll
    x_split = 1295
    c.polyline_arrow([(1250, 230), (x_split, 230), (x_split, 90), (1445, 90)],
                     label="1. Trúng Runner tự do", label_pos=(1365, 68), label_size=13)
    c.polyline_arrow([(1250, 230), (1445, 230)],
                     label="2. Trúng Phân thân\n(DecoyLure)", label_pos=(1352, 200), label_size=13)
    c.polyline_arrow([(1250, 230), (x_split, 230), (x_split, 371), (1445, 371)],
                     label="3. Trúng tường / Đạt 6m", label_pos=(1365, 396), label_size=13)

    c.save(os.path.join(OUT, "figA_3_egg_projectile_cage_flow.png"))


def render_figA_4():
    c = DrawIOCanvas(780, 1280)

    cx = 390
    c.box(155, 25, 470, 96, [
        ("Runner kích hoạt Decoy.Use(self, aim)", 16, True, False),
        ("(Cooldown = 7,0s)", 14, False, False),
    ])
    c.box(155, 165, 470, 82, [
        ("Instantiate(self.gameObject)", 15, True, False),
        ("ngay tại vị trí Runner", 14, False, False),
    ])
    c.box(95, 295, 590, 215, [
        ("SanitizeCloneComponents:", 15, True, False),
        ("- Gỡ PlayerBrain, khóa toàn bộ kỹ năng, không đưa vào TeamRoster", 13, False, False),
        ("- Physics.IgnoreCollision(Collider gốc, Collider phân thân)", 13, False, False),
        ("- Gắn DecoyLure(lifetime = 4,0s) vào DecoyLure.Active", 13, False, False),
    ], align="left", pad_x=18, line_gap=6)

    c.box(95, 560, 590, 230, [
        ("Gắn/Giữ IRunnerCloneBrain (RunnerAIBrain / RunnerFsmBrain)", 15, True, False),
        ("ConfigureAsClone(initialDir, angleBias = ±55°):", 14, True, False),
        ("- Đặt Blackboard.IsClone = true", 13, False, False),
        ("- Tách hướng chạy ±55° khỏi Runner thật & Không tìm chỗ nấp", 13, False, False),
    ], align="left", pad_x=18, line_gap=6)

    c.diamond(cx, 915, 290, 130, [
        ("Kết thúc vòng đời?", 15, True, False),
    ])

    c.box(155, 1140, 470, 100, [
        ("DecoyLure.Dismiss()", 16, True, False),
        ("Xóa khỏi DecoyLure.Active & Destroy", 14, False, False),
    ], border_width=2.5)

    c.polyline_arrow([(cx, 121), (cx, 165)])
    c.polyline_arrow([(cx, 247), (cx, 295)])
    c.polyline_arrow([(cx, 510), (cx, 560)])
    c.polyline_arrow([(cx, 790), (cx, 850)])

    # Two orthogonal exit branches from diamond -> Dismiss
    c.polyline_arrow([(245, 915), (195, 915), (195, 1075), (320, 1075), (320, 1140)],
                     label="Hết 4,0 giây", label_pos=(195, 1015), label_size=13)
    c.polyline_arrow([(535, 915), (585, 915), (585, 1075), (460, 1075), (460, 1140)],
                     label="Trúng đạn EggProjectile", label_pos=(585, 1015), label_size=13)

    c.save(os.path.join(OUT, "figA_4_decoy_clone_flow.png"))


def render_figA_5():
    c = DrawIOCanvas(1760, 1140)

    actors = [
        ("SpawnManager", 145),
        ("MatchController", 455),
        ("RoleRevealView", 855),
        ("Characters\n(4 Chaser, 4 Runner)", 1225),
        ("MatchHudView &\nMatchEndView", 1585),
    ]
    top_y = 25
    bot_y = 1045
    box_w = 240
    box_h = 64

    # Lifelines
    for _, ax in actors:
        c.dashed_line(ax, top_y + box_h, ax, bot_y, width=1.4, dash=7, gap=6)

    # Top & Bottom actor boxes
    for name, ax in actors:
        lines = [(l, 14, True, False) for l in name.split("\n")]
        c.box(ax - box_w / 2, top_y, box_w, box_h, lines)
        c.box(ax - box_w / 2, bot_y, box_w, box_h, lines)

    # Messages (white-backed labels so dashed lifelines never strike through text)
    c.polyline_arrow([(145, 140), (1225, 140)], head="solid")
    c.edge_label(685, 120, "Spawn 4v4 & Gán 1 Player + 7 NPC AI", size=14)

    c.polyline_arrow([(455, 195), (1225, 195)], head="solid")
    c.edge_label(840, 175, "Khóa toàn bộ 8 nhân vật (IsActionLocked = true)", size=14)

    c.polyline_arrow([(455, 250), (855, 250)], head="solid")
    c.edge_label(655, 230, "Hiển thị công bố vai trò (RoleReveal)", size=14)

    # Phase banner 1 (white box with solid black border)
    c.box(375, 285, 920, 44, [("Chuyển sang MatchPhase.HeadStart (10,0s)", 15, True, False)])

    c.polyline_arrow([(455, 390), (1225, 390)], head="solid")
    c.edge_label(840, 365, "Mở khóa 4 Runner (IsActionLocked = false)  |  Giữ khóa 4 Chaser (IsActionLocked = true)", size=13)

    c.polyline_arrow([(455, 445), (1585, 445)], head="solid")
    c.edge_label(1020, 425, "Hiện Banner nhiệm vụ theo vai trò + Đồng hồ chạy trước 10s", size=14)

    # Loop 1 frame
    c.loop_frame(415, 475, 1210, 110, tag="loop", guard="[3 giây cuối của HeadStart (3s → 1s)]")
    c.polyline_arrow([(455, 550), (1585, 550)], head="solid")
    c.edge_label(1020, 530, "Hiện chữ đếm ngược lớn giữa màn hình: \"3\" → \"2\" → \"1\" (DOTween Pop)", size=14)

    # Phase banner 2
    c.box(375, 610, 920, 44, [("Hết 10s  →  Chuyển sang MatchPhase.Playing (90,0s)", 15, True, False)])

    c.polyline_arrow([(455, 700), (1225, 700)], head="solid")
    c.edge_label(840, 680, "Mở khóa đồng loạt 4 Chaser (IsActionLocked = false)", size=14)

    c.polyline_arrow([(455, 750), (1585, 750)], head="solid")
    c.edge_label(1020, 730, "Hiện chữ lớn \"READY!\" (0,85s) & Bắt đầu đếm ngược 90s trận chính", size=14)

    # Loop 2 frame (self-loop on MatchController)
    c.loop_frame(220, 780, 590, 118, tag="loop", guard="[Mỗi khung hình Tick() trong Playing]")
    c.self_loop_arrow(455, 845, loop_w=54, loop_h=32)
    c.edge_label(515, 828, "MatchEvaluator.Evaluate(freeRunners, totalRunners, RemainingSeconds)", size=13)

    # Phase banner 3
    c.box(375, 920, 920, 44, [("Khi ChasersWin hoặc RunnersWin  →  MatchPhase.Ended", 15, True, False)])

    c.polyline_arrow([(455, 1005), (1585, 1005)], head="solid")
    c.edge_label(1020, 985, "Time.timeScale = 0 & Hiển thị MatchEndView (ROUND OVER! → BẠN THẮNG / BẠN THUA)", size=14)

    c.save(os.path.join(OUT, "figA_5_match_lifecycle_sequence.png"))


if __name__ == "__main__":
    render_figA_1()
    render_figA_2()
    render_figA_3()
    render_figA_4()
    render_figA_5()
