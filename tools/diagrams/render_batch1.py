import os, sys
sys.path.insert(0, os.path.dirname(__file__))
from drawio_lib import DrawIOCanvas

OUT = "docs/diagrams"


def render_fig1_1():
    c = DrawIOCanvas(1600, 620)
    # Root Selector
    c.box(610, 30, 380, 100, [
        ("Selector (?)", 18, True, False),
        ("Chọn nhánh ưu tiên đầu tiên khác Failure", 15, False, True),
    ])

    # Level 2
    c.box(130, 230, 340, 100, [
        ("Sequence (→)", 18, True, False),
        ("Thực thi tuần tự nếu điều kiện đúng", 15, False, True),
    ])
    c.box(690, 245, 220, 70, [
        ("Sequence (→)", 18, True, False),
    ])
    c.box(1190, 225, 340, 110, [
        ("ActionNode", 18, True, False),
        ("Hành vi mặc định b_(N-1)", 15, False, False),
        ("(Ví dụ: Wander)", 14, False, True),
    ])

    # Orthogonal tree bus from Root -> Level 2
    y_bus1 = 178
    c.polyline_arrow([(800, 130), (800, y_bus1), (300, y_bus1), (300, 230)],
                     label="Ưu tiên 1", label_pos=(300, 198))
    c.polyline_arrow([(800, 130), (800, 245)],
                     label="Ưu tiên 2", label_pos=(800, 198))
    c.polyline_arrow([(800, 130), (800, y_bus1), (1360, y_bus1), (1360, 225)],
                     label="Ưu tiên cuối (Fallback)", label_pos=(1360, 198))

    # Level 3
    c.box(40, 455, 250, 120, [
        ("ConditionNode", 16, True, False),
        ("Kiểm tra điều kiện C_0", 14, False, False),
        ("(Ví dụ: CanShoot?)", 14, False, True),
    ])
    c.box(330, 455, 250, 120, [
        ("ActionNode", 16, True, False),
        ("Thực thi hành động b_0", 14, False, False),
        ("(Ví dụ: AimAndShoot)", 14, False, True),
    ])
    c.box(620, 455, 250, 120, [
        ("ConditionNode", 16, True, False),
        ("Kiểm tra điều kiện C_1", 14, False, False),
        ("(Ví dụ: HasTarget?)", 14, False, True),
    ])
    c.box(910, 455, 250, 120, [
        ("ActionNode", 16, True, False),
        ("Thực thi hành động b_1", 14, False, False),
        ("(Ví dụ: ChaseTarget)", 14, False, True),
    ])

    y_bus2 = 385
    c.polyline_arrow([(300, 330), (300, y_bus2), (165, y_bus2), (165, 455)],
                     label="Bước 1", label_pos=(165, 415))
    c.polyline_arrow([(300, 330), (300, y_bus2), (455, y_bus2), (455, 455)],
                     label="Bước 2", label_pos=(455, 415))

    c.polyline_arrow([(800, 315), (800, y_bus2), (745, y_bus2), (745, 455)],
                     label="Bước 1", label_pos=(745, 415))
    c.polyline_arrow([(800, 315), (800, y_bus2), (1035, y_bus2), (1035, 455)],
                     label="Bước 2", label_pos=(1035, 415))

    c.save(os.path.join(OUT, "fig1_1_bt_node_types.png"))


def render_fig1_2():
    c = DrawIOCanvas(1680, 340)
    # 4 stages in one clean horizontal row + orthogonal bottom feedback loop
    c.cylinder(30, 55, 270, 155, [
        ("Môi trường Game 3D", 16, True, False),
        ("(Bản đồ, Vật cản,", 14, False, False),
        ("Đội hình 4v4)", 14, False, False),
    ])
    c.box(460, 65, 290, 130, [
        ("1. CẢM NHẬN (Sense)", 16, True, False),
        ("Quét bán kính tầm nhìn,", 14, False, False),
        ("Raycast LOS, Lọc mục tiêu", 14, False, False),
    ])
    c.box(910, 65, 290, 130, [
        ("2. SUY NGHĨ (Think)", 16, True, False),
        ("Đọc Blackboard & Duyệt", 14, False, False),
        ("Cây hành vi (Behavior Tree)", 14, False, False),
    ])
    c.box(1360, 65, 290, 130, [
        ("3. HÀNH ĐỘNG (Act)", 16, True, False),
        ("Điều hướng NavMesh,", 14, False, False),
        ("CharacterController & Kỹ năng", 14, False, False),
    ])

    # Forward straight arrows
    c.polyline_arrow([(300, 130), (460, 130)],
                     label="Trạng thái\nvật lý", label_pos=(380, 100), label_size=13)
    c.polyline_arrow([(750, 130), (910, 130)],
                     label="Cập nhật dữ liệu\nvào Blackboard", label_pos=(830, 96), label_size=13)
    c.polyline_arrow([(1200, 130), (1360, 130)],
                     label="Chọn nhánh hành vi\n(MoveTo / UseAbility)", label_pos=(1280, 96), label_size=13)

    # Bottom orthogonal feedback loop
    c.polyline_arrow([(1505, 195), (1505, 278), (165, 278), (165, 210)],
                     label="Thay đổi vị trí & trạng thái thế giới", label_pos=(835, 278), label_size=14)

    c.save(os.path.join(OUT, "fig1_2_sense_think_act_cycle.png"))


def render_fig2_1():
    c = DrawIOCanvas(1800, 640)

    # Left Group: FSM (6 -> 11 transitions, +5 new edges)
    c.group_box(25, 25, 845, 590, "1. Finite State Machine (ChaserFsmBrain): Mở rộng 6 → 11 chuyển tiếp (+5 cạnh mới)", title_size=16)

    # 4 FSM states arranged cleanly on a 2x2 grid for orthogonal edges
    c.circle(185, 200, 64, [("Shoot", 16, True, False)])
    c.circle(695, 200, 64, [("Wander", 16, True, False)])
    c.circle(185, 470, 64, [("Chase", 16, True, False)])
    c.circle(695, 470, (92, 68), [
        ("SearchState", 16, True, False),
        ("(Đỉnh mới)", 14, True, False),
    ], border_width=3.0)

    # Existing edges (thin dashed or normal 1.4px)
    c.polyline_arrow([(249, 178), (631, 178)], width=1.3, dashed=True,
                     label="2 cạnh cũ (Shoot ↔ Wander)", label_pos=(440, 156), label_size=12)
    c.polyline_arrow([(165, 264), (165, 406)], width=1.3, dashed=True,
                     label="2 cạnh cũ", label_pos=(106, 335), label_size=12)
    c.polyline_arrow([(205, 406), (205, 264)], width=1.3, dashed=True)
    c.polyline_arrow([(245, 448), (440, 448), (440, 222), (631, 222)], width=1.3, dashed=True,
                     label="2 cạnh cũ (Chase ↔ Wander)", label_pos=(440, 245), label_size=12)

    # 5 NEW bold solid orthogonal edges connected to SearchState
    # +1: Shoot -> SearchState
    c.polyline_arrow([(249, 200), (540, 200), (540, 430), (603, 430)], width=2.5,
                     label="CanStartSearch (+1)", label_pos=(540, 310), label_size=13)
    # +2: Chase -> SearchState
    c.polyline_arrow([(249, 470), (603, 470)], width=2.5,
                     label="CanStartSearch (+2)", label_pos=(425, 470), label_size=13)
    # +3: SearchState -> Shoot
    c.polyline_arrow([(695, 538), (695, 580), (62, 580), (62, 200), (121, 200)], width=2.5,
                     label="CanShoot (+3)", label_pos=(360, 580), label_size=13)
    # +4: SearchState -> Chase
    c.polyline_arrow([(603, 505), (185, 505), (185, 534)], width=2.5, head=None)
    # clean +4 below Chase
    # Better: route +4 cleanly from SearchState bottom-left to Chase bottom
    c.d.rectangle((180 * 2, 500 * 2, 604 * 2, 536 * 2), fill=(255, 255, 255))
    c.circle(185, 470, 64, [("Chase", 16, True, False)])
    c.polyline_arrow([(630, 520), (630, 548), (220, 548), (220, 526)], width=2.5,
                     label="ChaseNotShoot (+4)", label_pos=(425, 548), label_size=13)
    # +5: SearchState -> Wander
    c.polyline_arrow([(695, 402), (695, 264)], width=2.5,
                     label="search.IsOver (+5)", label_pos=(765, 333), label_size=13)

    # Right Group: Behavior Tree (8 -> 9 Nodes, +1 Node only)
    c.group_box(900, 25, 875, 590, "2. Behavior Tree (ChaserAIBrain): Mở rộng 8 → 9 Nodes (Chỉ chèn +1 Node)", title_size=16)

    c.box(1235, 95, 210, 60, [("Selector (Root)", 16, True, False)])

    # Level 2
    c.box(940, 255, 190, 64, [("Sequence: Bắn", 15, True, False)])
    c.box(1165, 255, 190, 64, [("Sequence: Đuổi", 15, True, False)])
    c.box(1385, 240, 215, 94, [
        ("ActionNode:", 14, True, False),
        ("SearchBranch", 15, True, False),
        ("(+1 Node duy nhất", 13, True, False),
        ("được thêm vào)", 13, True, False),
    ], border_width=3.2)
    c.box(1625, 255, 130, 64, [("ActionNode:", 13, False, False), ("Wander", 15, True, False)])

    y_bt1 = 200
    c.polyline_arrow([(1340, 155), (1340, y_bt1), (1035, y_bt1), (1035, 255)], label="1", label_pos=(1035, 222))
    c.polyline_arrow([(1340, 155), (1340, y_bt1), (1260, y_bt1), (1260, 255)], label="2", label_pos=(1260, 222))
    c.polyline_arrow([(1340, 155), (1340, y_bt1), (1492, y_bt1), (1492, 240)], width=2.8,
                     label="3 (Chèn mới)", label_pos=(1492, 212))
    c.polyline_arrow([(1340, 155), (1340, y_bt1), (1690, y_bt1), (1690, 255)], label="4", label_pos=(1690, 222))

    # Level 3
    c.box(920, 445, 110, 62, [("CanShoot", 14, False, False)])
    c.box(1045, 445, 120, 62, [("AimAndShoot", 14, False, False)])
    c.box(1195, 445, 110, 62, [("HasTarget", 14, False, False)])
    c.box(1320, 445, 120, 62, [("ChaseTarget", 14, False, False)])

    y_bt2 = 380
    c.polyline_arrow([(1035, 319), (1035, y_bt2), (975, y_bt2), (975, 445)])
    c.polyline_arrow([(1035, 319), (1035, y_bt2), (1105, y_bt2), (1105, 445)])
    c.polyline_arrow([(1260, 319), (1260, y_bt2), (1250, y_bt2), (1250, 445)])
    c.polyline_arrow([(1260, 319), (1260, y_bt2), (1380, y_bt2), (1380, 445)])

    c.save(os.path.join(OUT, "fig2_1_bt_vs_fsm_search_extension.png"))


def render_fig2_2():
    # Two clean side-by-side panels (a) Chaser Sensor Stickiness & (b) Runner Flee Hysteresis
    c = DrawIOCanvas(1680, 680)

    # Panel (a) Left
    c.group_box(25, 25, 810, 630, "(a) Khóa mục tiêu có độ bám dính (Chaser Sensor)", title_size=17)
    c.circle(430, 145, 54, [("Chaser", 17, True, False)])

    c.box(65, 445, 330, 155, [
        ("Mục tiêu đang đuổi A", 16, True, False),
        ("d_A = 9,0m  →  Score_A =", 14, False, False),
        ("0,64 × 81 = 51,84", 15, True, False),
        ("(Bán kính giữ dấu: 13,8m)", 14, False, True),
    ], border_width=2.6)
    c.box(465, 445, 330, 155, [
        ("Mục tiêu mới xuất hiện B", 16, True, False),
        ("d_B = 8,0m  →  Score_B =", 14, False, False),
        ("1,00 × 64 = 64,00", 15, True, False),
        ("(Bán kính phát hiện: 12,0m)", 14, False, True),
    ])

    y_mid = 265
    c.polyline_arrow([(430, 199), (430, y_mid), (230, y_mid), (230, 445)], width=2.4,
                     label="Giữ nguyên mục tiêu A\nvì Score_A < Score_B", label_pos=(230, 345), label_size=14)
    c.polyline_arrow([(430, 199), (430, y_mid), (630, y_mid), (630, 445)], width=1.8, dashed=True,
                     label="Bỏ qua B dù B gần hơn 1m", label_pos=(630, 345), label_size=14)

    # Panel (b) Right
    c.group_box(865, 25, 790, 630, "(b) Cơ chế trễ hai ngưỡng chạy trốn (Runner Flee Hysteresis)", title_size=17)
    c.box(1060, 110, 400, 120, [
        ("Trạng thái An toàn (Wander)", 16, True, False),
        ("IsFleeing = false", 15, False, True),
    ])
    c.box(1060, 465, 400, 120, [
        ("Trạng thái Đe dọa (Hide / Flee)", 16, True, False),
        ("IsFleeing = true", 15, False, True),
    ])

    # Straight orthogonal downward arrow on left, upward arrow on right
    c.polyline_arrow([(1150, 230), (1150, 465)], width=2.2,
                     label="Kích hoạt khi\nd ≤ R_enter (9,0m)", label_pos=(1045, 348), label_size=14)
    c.polyline_arrow([(1370, 465), (1370, 230)], width=2.2,
                     label="Chỉ thoát khi d > R_exit (12,15m)\n(Vùng đệm chống giật 3,15m)", label_pos=(1490, 348), label_size=14)

    c.save(os.path.join(OUT, "fig2_2_sensor_stickiness_hysteresis.png"))


def render_fig2_3():
    # Two clean side-by-side panels (a) TryFindCoverPoint & (b) PickBestFleePoint
    c = DrawIOCanvas(1680, 700)

    # Panel (a) Left: TryFindCoverPoint
    c.group_box(25, 25, 810, 650, "(a) Tìm điểm nấp sau vật cản (TryFindCoverPoint)", title_size=17)
    c.circle(595, 130, 56, [("Chaser", 16, True, False), ("(Đe dọa)", 14, False, False)])
    c.box(425, 295, 340, 88, [
        ("Chướng ngại vật / Tường chắn", 16, True, False),
    ])
    c.circle(175, 339, 52, [("Runner", 16, True, False)])
    c.box(225, 515, 430, 120, [
        ("Điểm nấp hợp lệ C*", 16, True, False),
        ("(Tia nhìn từ Chaser tới C*", 14, False, False),
        ("bị Tường chắn khuất LOS)", 14, False, False),
    ], border_width=2.6)

    c.polyline_arrow([(595, 186), (595, 295)], dashed=True,
                     label="Raycast LOS bị chặn", label_pos=(595, 240), label_size=14)
    c.polyline_arrow([(595, 383), (595, 515)], dashed=True,
                     label="Khuất tầm nhìn", label_pos=(670, 448), label_size=14)
    c.polyline_arrow([(175, 391), (175, 575), (225, 575)], width=2.2,
                     label="Quét 12 hướng trên NavMesh\n(Bán kính 10m) → Chọn C*", label_pos=(195, 458), label_size=13)

    # Panel (b) Right: PickBestFleePoint
    c.group_box(865, 25, 790, 650, "(b) Quét 7 góc chạy trốn khi không có chỗ nấp (PickBestFleePoint)", title_size=17)
    c.circle(1260, 125, 52, [("Chaser", 16, True, False)])
    c.circle(1260, 305, 52, [("Runner", 16, True, False)])

    c.box(920, 530, 260, 92, [
        ("[X] Tường chắn", 16, True, False),
        ("(Loại)", 14, False, True),
    ])
    c.box(1320, 530, 290, 92, [
        ("Đích thoát hiểm P*", 16, True, False),
        ("(Hợp lệ trên NavMesh)", 14, False, True),
    ], border_width=2.6)

    c.polyline_arrow([(1260, 177), (1260, 253)], width=2.0,
                     label="Hướng đuổi", label_pos=(1260, 215), label_size=14)

    y_split = 405
    c.polyline_arrow([(1260, 357), (1260, y_split), (1050, y_split), (1050, 530)], dashed=True,
                     label="Góc 0°: Vướng tường\nngoài NavMesh (Loại)", label_pos=(1050, 462), label_size=13)
    c.polyline_arrow([(1260, 357), (1260, y_split), (1465, y_split), (1465, 530)], width=2.6,
                     label="Quét ±40°, ±80°, ±120°\n→ Chọn góc +40° tối ưu", label_pos=(1465, 462), label_size=13)

    c.save(os.path.join(OUT, "fig2_3_cover_and_flee_navmesh.png"))


if __name__ == "__main__":
    render_fig1_1()
    render_fig1_2()
    render_fig2_1()
    render_fig2_2()
    render_fig2_3()
