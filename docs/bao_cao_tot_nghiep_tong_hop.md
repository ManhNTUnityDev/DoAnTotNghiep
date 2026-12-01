# HỌC VIỆN CÔNG NGHỆ BƯU CHÍNH VIỄN THÔNG
## KHOA ĐA PHƯƠNG TIỆN
**-------------o0o-------------**

# ĐỒ ÁN TỐT NGHIỆP

**TÊN ĐỀ TÀI:**
**“Nghiên cứu Behavior Tree thích ứng cho điều khiển hành vi NPC trong game đuổi bắt”**

| Thông tin | | Chi tiết |
| :--- | :---: | :--- |
| **Giảng viên hướng dẫn** | : | *(Điền tên Giảng viên hướng dẫn)* |
| **Sinh viên thực hiện** | : | Nhóm 24 |
| **Khóa** | : | 2022 - 2027 |
| **Hệ** | : | Đại học chính quy |

*Hà Nội, 12/2026*

---

## LỜI CẢM ƠN

Lời đầu tiên, nhóm chúng em xin chân thành cảm ơn các thầy, các cô trong Khoa Đa phương tiện, cũng như Học viện Công nghệ Bưu chính Viễn thông đã tạo điều kiện và tận tình giảng dạy, hướng dẫn chúng em trong suốt những năm học vừa qua. Những kiến thức nền tảng về lập trình trò chơi, trí tuệ nhân tạo, đồ họa máy tính và thiết kế đa phương tiện chính là hành trang quý báu giúp chúng em thực hiện đồ án này và tự tin bước vào môi trường làm việc thực tế.

Đặc biệt, chúng em xin gửi lời cảm ơn sâu sắc tới giảng viên hướng dẫn đã tận tình định hướng, chỉ bảo phương pháp nghiên cứu thực nghiệm và đóng góp những ý kiến chuyên môn quý báu giúp nhóm hoàn thành đồ án tốt nghiệp này. Trong quá trình thực hiện, các thành viên trong nhóm đã cùng nhau trao đổi, hỗ trợ và chia sẻ công việc để xây dựng sản phẩm thực nghiệm và hoàn thiện báo cáo. Tuy nhiên, do kiến thức và thời gian còn hạn chế, đồ án không tránh khỏi những thiếu sót. Chúng em rất mong nhận được những ý kiến đóng góp từ quý thầy cô trong hội đồng để hoàn thiện hơn trong học tập và công việc sau này.

Cuối cùng, chúng em xin kính chúc quý thầy cô trong Khoa Đa phương tiện luôn mạnh khỏe, hạnh phúc và thành công trong sự nghiệp trồng người.

Chúng em xin chân thành cảm ơn!

*Hà Nội, tháng 12 năm 2026*  
**Nhóm sinh viên thực hiện**

---

## MỤC LỤC

- **LỜI CẢM ƠN**
- **MỤC LỤC**
- **DANH MỤC HÌNH VẼ**
- **DANH MỤC BẢNG BIỂU**
- **DANH MỤC THUẬT NGỮ VIẾT TẮT**
- **LỜI MỞ ĐẦU**
  - 1. Lý do chọn đề tài
  - 2. Mục đích nghiên cứu
  - 3. Đối tượng và phạm vi nghiên cứu
    - 3.1. Đối tượng nghiên cứu
    - 3.2. Phạm vi nghiên cứu
  - 4. Phương pháp nghiên cứu
  - 5. Ý nghĩa khoa học và thực tiễn
  - 6. Bố cục báo cáo
- **PHẦN 1: TỔNG QUAN LÝ THUYẾT**
  - 1.1. Thể loại game đuổi bắt bất đối xứng và bài toán điều khiển NPC
    - 1.1.1. Đặc trưng của thể loại game hành động đuổi bắt bất đối xứng
    - 1.1.2. Vai trò của NPC đồng đội và NPC đối thủ trong trải nghiệm người chơi đơn
    - 1.1.3. Yêu cầu kỹ thuật đối với hệ thống AI trong môi trường 3D thời gian thực
  - 1.2. Lý thuyết về điều khiển chuyển động và nhận thức môi trường của tác tử
    - 1.2.1. Mô hình tác tử thông minh: Chu trình Cảm nhận – Suy nghĩ – Hành động (Sense – Think – Act)
    - 1.2.2. Lý thuyết hành vi lái (Steering Behaviors) và tránh vật cản cục bộ (RVO)
    - 1.2.3. Biểu diễn không gian 3D bằng lưới điều hướng (NavMesh) và tìm đường ngắn nhất
    - 1.2.4. Mô hình nhận thức thị giác, kiểm tra đường nhìn thẳng (LOS Raycast) và hiện tượng dao động trạng thái
    - 1.2.5. Định nghĩa “hành vi NPC tự nhiên và hiệu quả” trong game đuổi bắt
  - 1.3. Các khái niệm nền tảng về kiến trúc ra quyết định trong Game AI
    - 1.3.1. Máy trạng thái hữu hạn (Finite State Machine – FSM)
    - 1.3.2. Cây hành vi (Behavior Tree – BT)
    - 1.3.3. Bộ nhớ chia sẻ (Blackboard) và kiến trúc tách biệt Bộ não – Thân xác (Brain – Body Separation)
    - 1.3.4. Hệ thống điều hướng và di chuyển lai (Hybrid Movement)
    - 1.3.5. Mối quan hệ giữa các khái niệm
  - 1.4. Công cụ và nền tảng sử dụng
    - 1.4.1. Unity 6 và các thành phần sử dụng
    - 1.4.2. Ngôn ngữ C#, khung tiêm phụ thuộc VContainer và các mẫu thiết kế
    - 1.4.3. Git, Assembly Definition và công cụ tự động hóa thực nghiệm
  - 1.5. Tiểu kết chương
- **PHẦN 2: NGHIÊN CỨU VỀ KIẾN TRÚC BEHAVIOR TREE VÀ HỆ THỐNG ĐIỀU KHIỂN HÀNH VI NPC**
  - 2.1. Nghiên cứu và so sánh các kiến trúc ra quyết định cho NPC
    - 2.1.1. Tổng quan bài toán ra quyết định theo thứ tự ưu tiên trong game thời gian thực
    - 2.1.2. Khảo sát các kiến trúc ra quyết định phổ biến (FSM, HFSM, BT, Utility AI, GOAP)
    - 2.1.3. So sánh định tính và định lượng chuyên sâu giữa Behavior Tree (BT) và Finite State Machine (FSM)
  - 2.2. Phân loại các biến thể kỹ thuật của Behavior Tree và lựa chọn cơ chế thực thi
    - 2.2.1. Bốn tiêu chí cốt lõi phân loại các biến thể kỹ thuật Behavior Tree
    - 2.2.2. Phân loại theo cơ chế thực thi (Execution Model): So sánh định tính và định lượng giữa Tick-based / Polling BT với Event-Driven BT
    - 2.2.3. Phân loại theo logic ra quyết định (Decision Logic)
    - 2.2.4. Phân loại theo kiến trúc dữ liệu và bộ nhớ trong Unity C# (Architecture)
    - 2.2.5. Phân loại theo cấu trúc đồ thị và lai ghép (Topology & Hybrid)
    - 2.2.6. Đánh giá tổng hợp và lựa chọn phương án kỹ thuật BT cho dự án
  - 2.3. Nghiên cứu các thuật toán nhận thức, chọn hướng và chống dao động trạng thái cho NPC đuổi bắt
    - 2.3.1. Bài toán nhận thức thị giác có vật cản che khuất (Line-of-Sight Raycast)
    - 2.3.2. Bài toán nhảy mục tiêu và thuật toán khóa mục tiêu có độ bám dính (Target Stickiness & Retain Radius)
    - 2.3.3. Bài toán giật trạng thái ở rìa vùng đe dọa và cơ chế trễ hai ngưỡng (Flee Hysteresis)
    - 2.3.4. Các thuật toán hình học chọn hướng trên NavMesh (Multi-angle Flee, Cover Point, Search Sweep, Forward-biased Wander)
    - 2.3.5. Phương pháp kiểm định và đo đạc thực nghiệm kiến trúc AI
  - 2.4. Tiểu kết chương
- **PHẦN 3: THIẾT KẾ VÀ XÂY DỰNG HỆ THỐNG GAME & AI NPC**
  - 3.1. Thiết kế trò chơi (GDD) và các phân hệ nền tảng
    - 3.1.1. Tổng quan thiết kế trò chơi ChaseGame
    - 3.1.2. Kiến trúc tổng thể tách biệt Brain – Body và tiêm phụ thuộc VContainer
    - 3.1.3. Thực thể nhân vật (Character) và cơ chế khóa lệnh (Command Gating)
    - 3.1.4. Cơ chế di chuyển lai (Hybrid Movement: Mode Direction và Mode Agent)
    - 3.1.5. Điều khiển người chơi (PlayerBrain) và Camera Orbit 3D chống xuyên tường
    - 3.1.6. Hệ thống Kỹ năng chiến thuật (Gun/EggProjectile, SpeedBoost, Decoy/DecoyLure)
    - 3.1.7. Hệ thống Bắt giam (JailService) và Lồng giam vật lý tại chỗ (Cage)
    - 3.1.8. Vòng đời trận đấu, giai đoạn chạy trước (Head-Start) và Luật thắng/thua
    - 3.1.9. Hệ thống khởi tạo trận đấu (SpawnManager, TeamRoster) và Hoạt ảnh (BlendTree)
    - 3.1.10. Hệ thống giao diện người dùng (Menu, Role Reveal, HUD, Aim Assist)
  - 3.2. Xây dựng hệ thống AI NPC dựa trên Tick-based Behavior Tree và khung đối chứng FSM
    - 3.2.1. Kiến trúc khung điều khiển AIBrain và cơ chế Throttled Tick (8 Hz) lệch pha ngẫu nhiên
    - 3.2.2. Cài đặt lõi Tick-based / Polling Behavior Tree Engine thuần C#
    - 3.2.3. Thiết kế bộ nhớ Blackboard và cấu hình tham số AIConfig
    - 3.2.4. Xây dựng cảm biến thị giác Sensor, kiểm tra LOS xuyên đồng đội và khóa mục tiêu Stickiness
    - 3.2.5. Thiết kế thư viện hành động dùng chung (AIActions, ChaserActions, RunnerActions)
    - 3.2.6. Thiết kế và cài đặt cây hành vi phe Đi săn (ChaserAIBrain)
    - 3.2.7. Thiết kế và cài đặt cây hành vi phe Chạy trốn (RunnerAIBrain) và chế độ Phân thân
    - 3.2.8. Xây dựng phiên bản đối chứng Finite State Machine (ChaserFsmBrain và RunnerFsmBrain)
    - 3.2.9. Bộ công cụ đo đạc thống kê quyết định (DecisionStats) và mô hình chuỗi tăng dần (PriorityModel)
  - 3.3. Tiểu kết chương
- **PHẦN 4: ĐÁNH GIÁ KẾT QUẢ**
  - 4.1. Kết quả xây dựng sản phẩm
  - 4.2. Kiểm thử tính đúng đắn (Verification)
    - 4.2.1. Kiểm thử đơn vị trong EditMode
    - 4.2.2. Kiểm thử tích hợp kịch bản tình huống trong PlayMode (C1–C5 và R1–R5)
  - 4.3. Thực nghiệm đánh giá và so sánh định lượng Behavior Tree (Tick-based BT) với FSM
    - 4.3.1. Thiết lập môi trường thực nghiệm và kiểm định tốc độ mô phỏng (1x vs. 3x)
    - 4.3.2. Đánh giá kết quả lối chơi và hiệu năng trên 240 trận mô phỏng 8 AI (Baseline và Extended)
    - 4.3.3. Đánh giá định lượng chi phí mở rộng hành vi mới (Cost of Extension)
    - 4.3.4. Đánh giá độ phức tạp cấu trúc và chi phí chọn nhánh theo quy mô hành vi ($N = 2\dots 10$)
    - 4.3.5. Nhận xét chung
  - 4.4. Đánh giá theo mục tiêu nghiên cứu
  - 4.5. Hạn chế và hướng phát triển
  - 4.6. Tiểu kết chương
- **KẾT LUẬN**
- **TÀI LIỆU THAM KHẢO**

---

## DANH MỤC HÌNH VẼ

- **Hình 1.1.** Chu trình Cảm nhận – Suy nghĩ – Hành động (*Sense – Think – Act*) của tác tử NPC trong game thời gian thực
- **Hình 1.2.** Minh họa chuỗi kết nối từ Dữ liệu nhận thức (`Sensor` & `Blackboard`) qua Bộ não quyết định (`AIBrain`) tới Thân xác thực thi (`Character` & `Hybrid Movement`)
- **Hình 2.1.** Cấu trúc 4 loại Node nền tảng trong Behavior Tree (`Selector`, `Sequence`, `ConditionNode`, `ActionNode`)
- **Hình 2.2.** Sơ đồ trực quan đối chiếu cấu trúc mở rộng khi thêm hành vi `Search` cho Chaser: Behavior Tree chỉ tăng +1 Node (`8 → 9`) so với FSM phải nối thêm +5 cạnh chuyển tiếp (`6 → 11`)
- **Hình 2.3.** Sơ đồ luồng thực thi đối chiếu trực tiếp giữa kỹ thuật **Tick-based / Polling BT (Throttled 8 Hz)** và kỹ thuật **Event-Driven BT (Observer Abort)**
- **Hình 2.4.** Minh họa hình học thuật toán `Sensor`: dịch điểm gốc tia `Raycast` (`bodyClearance`), vùng bám dính mục tiêu (`RetainRadius`) và hai ngưỡng chạy trốn (`Flee Hysteresis`)
- **Hình 2.5.** Minh họa thuật toán quét 7 góc thoát hiểm (`PickBestFleePoint`) và quét 12 hướng tìm điểm nấp khuất tầm nhìn (`TryFindCoverPoint`) trên `NavMesh`
- **Hình 3.1.** Kiến trúc tổng thể các phân hệ trong *ChaseGame*, mô hình tách biệt **Brain – Body** và luồng tiêm phụ thuộc `VContainer` (`GameLifetimeScope`)
- **Hình 3.2.** Lưu đồ hoạt động của cơ chế di chuyển lai (**Hybrid Movement**): phối hợp `Mode.Direction` (Player) và `Mode.Agent` (NPC AI) trên cùng một `CharacterMovement`
- **Hình 3.3.** Lưu đồ chuỗi tương tác xoay Camera Orbit 3D đa điểm (`CameraLookTouchPad` $\rightarrow$ `SimpleFollowCamera`) và di chuyển tương đối theo hướng nhìn Camera (`PlayerBrain`)
- **Hình 3.4.** Lưu đồ cơ chế kỹ năng Bắn đạn trứng (`Gun` $\rightarrow$ `EggProjectile` quét `SphereCastAll` $\rightarrow$ `JailService` dựng lồng giam `Cage`)
- **Hình 3.5.** Lưu đồ cơ chế kỹ năng Phân thân mồi nhử AI độc lập (`Decoy` nhân bản runtime, lọc component và tách hướng chạy $\pm 50^\circ \sim 55^\circ$)
- **Hình 3.6.** Biểu đồ tuần tự vòng đời trận đấu: Mở thẻ vai trò (`RoleReveal`) $\rightarrow$ Chạy trước 10 giây khóa Chaser (`HeadStart` + đếm ngược `3 – 2 – 1 – READY!`) $\rightarrow$ Trận chính 90 giây (`Playing`) $\rightarrow$ Kết thúc (`Ended`)
- **Hình 3.7.** Hình chụp tổng quan bản đồ 3D của *ChaseGame* trong Unity Editor có bật lớp phủ lưới điều hướng `NavMesh` màu xanh dương (`screenshots/fig3_7_map_navmesh_editor.png`)
- **Hình 3.8.** Hình chụp giao diện mở thẻ công bố vai trò đầu trận (`RoleRevealView`) và màn hình đếm ngược giai đoạn chạy trước 10 giây kèm giao diện điều khiển HUD (`MatchHudView`) (`screenshots/fig3_8_role_reveal_and_hud.png`)
- **Hình 3.9.** Hình chụp thực tế kỹ năng trong trận đấu: (a) Phe Chaser bắn đạn trứng `EggProjectile` nhốt Runner vào lồng giam vật lý `Cage`; (b) Phe Runner kích hoạt kỹ năng phân thân mồi nhử `Decoy` tách hướng chạy (`screenshots/fig3_9_gameplay_egg_cage_decoy.png`)
- **Hình 3.10.** Sơ đồ lớp (Class Diagram) của phân hệ AI: `AIBrain`, `BehaviourTreeBrain`, `FsmBrain`, `Blackboard`, `Sensor` và gói `ChaseGame.AI.BehaviourTree`
- **Hình 3.11.** Sơ đồ cây hành vi (Behavior Tree) của NPC Đi săn (`ChaserAIBrain` – 9 nodes, 4 mức ưu tiên)
- **Hình 3.12.** Sơ đồ cây hành vi (Behavior Tree) của NPC Chạy trốn (`RunnerAIBrain` – 9 nodes, `Selector` lồng nhau)
- **Hình 3.13.** Sơ đồ máy trạng thái hữu hạn đối chứng của hai phe (`ChaserFsmBrain`: 4 trạng thái, 11 chuyển tiếp; `RunnerFsmBrain`: 3 trạng thái, 6 chuyển tiếp)
- **Hình 3.14.** Hình chụp trực quan hóa Gizmos/Debug hành vi chiến thuật của NPC trong Scene/Game View: tia kiểm tra tầm nhìn `Raycast LOS` của Chaser, điểm lùng sục `Search` và điểm ẩn nấp `CoverPoint` sau tường của Runner (`screenshots/fig3_14_ai_debug_gizmos.png`)
- **Hình 4.1.** Tổng hợp hình ảnh sản phẩm *ChaseGame* hoàn chỉnh qua các màn hình: Menu chính (`MainMenuView`), Trận đấu 4v4 đang diễn ra và Bảng kết quả cuối trận (`MatchEndView`) (`screenshots/fig4_1_product_overview.png`)
- **Hình 4.2.** Hình chụp cửa sổ `Unity Test Runner` xác nhận 100% các bài kiểm thử đơn vị (EditMode) và 10 kịch bản tình huống (PlayMode `C1–C5`, `R1–R5`) vượt qua kiểm định trên cả BT và FSM (`screenshots/fig4_2_test_runner_pass.png`)
- **Hình 4.3.** Biểu đồ tỉ lệ thắng của phe Chaser qua 4 cặp đấu (`bt_bt`, `fsm_fsm`, `bt_fsm`, `fsm_bt`) kèm khoảng tin cậy Wilson 95% trên 120 trận mô phỏng (`win_rate.png`)
- **Hình 4.4.** Biểu đồ hộp (*Boxplot*) phân bố thời gian bắt giữ Runner cuối cùng giữa các cặp đấu BT và FSM (`capture_time_boxplot.png`)
- **Hình 4.5.** Biểu đồ thời gian thực thi trung bình mỗi nhịp quyết định (`decide_ms`) của Chaser và Runner trên hai kiến trúc BT và FSM (`decide_ms.png`)
- **Hình 4.6.** Biểu đồ tần suất chuyển đổi hành vi mỗi phút (`switches/min`) giữa các cặp đấu sau khi mở rộng hành vi (`behaviour_changes.png`)
- **Hình 4.7.** Biểu đồ tốc độ tăng trưởng kích thước cấu trúc: Số Node của BT tăng tuyến tính $3N - 1$ so với số Chuyển tiếp của FSM tăng bậc hai $N(N - 1)$ khi số hành vi tăng từ $N = 2$ đến $N = 10$ (`scaling.png`)
- **Hình 4.8.** Biểu đồ chi phí thời gian chọn nhánh (`ns/tick`) theo số lượng hành vi $N = 2\dots 10$ của 4 mô hình: `BT`, `FSM pure`, `FSM ordered` và `FSM any-state` (`selection_cost.png`)

---

## DANH MỤC BẢNG BIỂU

- **Bảng 1.1.** Các mẫu thiết kế phần mềm (Design Patterns) được sử dụng trong đề tài
- **Bảng 1.2.** Các vấn đề nghiên cứu của đề tài, lý thuyết nền tảng và các phần phát triển tiếp theo
- **Bảng 2.1.** So sánh tổng quan 5 kiến trúc ra quyết định phổ biến trong Game AI (FSM, HFSM, Behavior Tree, Utility AI, GOAP)
- **Bảng 2.2.** Bảng so sánh theo nhóm tiêu chí **Định tính** giữa Behavior Tree (BT) và Finite State Machine (FSM)
- **Bảng 2.3.** Bảng hệ thống hóa nhóm chỉ số **Định lượng** dùng để đo đạc và đối chiếu giữa Behavior Tree (BT) và Finite State Machine (FSM)
- **Bảng 2.4.** Phân loại các biến thể kỹ thuật Behavior Tree theo 4 tiêu chí cốt lõi
- **Bảng 2.5.** Bảng so sánh **Định tính và Định lượng** giữa kỹ thuật **Tick-based / Polling BT** (Mỗi frame vs. Throttled $8\text{ Hz}$) và **Event-Driven BT** (Observer Abort)
- **Bảng 2.6.** So sánh các biến thể kiến trúc dữ liệu và bộ nhớ BT trong Unity C# (*Instanced BT*, *Shared / Stateless BT*, *Data-Oriented BT*)
- **Bảng 2.7.** Tổng hợp các hiện tượng bất thường trong nhận thức/di chuyển của NPC và giải pháp thuật toán khắc phục
- **Bảng 2.8.** Tổng hợp các phương pháp và kỹ thuật được lựa chọn để áp dụng vào hệ thống *ChaseGame*
- **Bảng 3.1.** Tóm tắt thiết kế trò chơi *ChaseGame* (GDD)
- **Bảng 3.2.** Bảng đối chiếu thông số cơ bản và bộ kỹ năng bất đối xứng giữa hai phe `Team.Chaser` và `Team.Runner`
- **Bảng 3.3.** Các phân hệ chính và đăng ký Dependency Injection trong `GameLifetimeScope`
- **Bảng 3.4.** Đối chiếu hai chế độ hoạt động của cơ chế di chuyển lai (`CharacterMovement`: `Mode.Direction` và `Mode.Agent`)
- **Bảng 3.5.** Đặc tả thông số kỹ thuật của 3 kỹ năng chiến thuật (`Gun`/`EggProjectile`, `SpeedBoost`, `Decoy`/`DecoyLure`)
- **Bảng 3.6.** Các giai đoạn trong vòng đời trận đấu (`MatchPhase`) và cơ chế khóa hành động
- **Bảng 3.7.** Các lớp cốt lõi trong gói `ChaseGame.AI.BehaviourTree`
- **Bảng 3.8.** Cấu trúc các trường dữ liệu nhận thức và trạng thái nhớ trên `Blackboard`
- **Bảng 3.9.** Bộ tham số cấu hình AI trong `AIConfig.asset`
- **Bảng 3.10.** Đặc tả thứ tự ưu tiên các nhánh điều kiện và hành động của cây hành vi `ChaserAIBrain`
- **Bảng 3.11.** Đặc tả thứ tự ưu tiên các nhánh điều kiện và hành động của cây hành vi `RunnerAIBrain`
- **Bảng 3.12.** Bảng chuyển tiếp trạng thái tường minh của `ChaserFsmBrain` (11 chuyển tiếp) và `RunnerFsmBrain` (6 chuyển tiếp)
- **Bảng 4.1.** Các thành phần đã hoàn thành của sản phẩm *ChaseGame*
- **Bảng 4.2.** Tổng hợp các bộ kiểm thử đơn vị (EditMode) và kiểm thử kịch bản tình huống (PlayMode `C1–C5`, `R1–R5`)
- **Bảng 4.3.** Đối chiếu kết quả mô phỏng ở tốc độ thời gian $1\times$ và $3\times$ (kiểm định độ tin cậy của môi trường benchmark)
- **Bảng 4.4.** Kết quả thống kê 120 trận mô phỏng sau mở rộng theo kiến trúc bộ não từng phe ($n = 60$ mỗi phía) và theo 4 cặp đấu ($n = 30$ mỗi cặp)
- **Bảng 4.5.** So sánh các chỉ số hành vi và thời gian quyết định trước (`Baseline`) và sau khi mở rộng thêm hành vi mới (`Extended`) trên 240 trận
- **Bảng 4.6.** Chi phí định lượng khi mở rộng thêm 1 hành vi mới (*Cost of Extension*: $\Delta\text{Nodes}$, $\Delta\text{Transitions}$, $\Delta\text{LOC}$) giữa BT và FSM
- **Bảng 4.7.** Kích thước cấu trúc và chi phí thời gian chọn nhánh (`ns/tick`) theo số lượng hành vi $N = 2\dots 10$ của 4 mô hình trên `PriorityModel`
- **Bảng 4.8.** Số liệu mã nguồn tĩnh (*Static Metrics*: số Node, số State, số Transition, số dòng mã thực `LOC`) của toàn bộ phân hệ AI
- **Bảng 4.9.** Đánh giá mức độ đạt được của các mục tiêu nghiên cứu
- **Bảng 4.10.** Tổng hợp hạn chế hiện tại và hướng phát triển theo mức độ ưu tiên

---

## DANH MỤC THUẬT NGỮ VIẾT TẮT

| Viết tắt | Tiếng Anh đầy đủ | Ý nghĩa tiếng Việt |
| :--- | :--- | :--- |
| **3D** | Three-dimensional | Không gian ba chiều (đồ họa và vật lý ba chiều) |
| **AI** | Artificial Intelligence | Trí tuệ nhân tạo |
| **BT** | Behavior Tree | Cây hành vi – kiến trúc điều khiển quyết định phân cấp |
| **CI** | Confidence Interval | Khoảng tin cậy thống kê (khoảng tin cậy Wilson 95%) |
| **CPU** | Central Processing Unit | Bộ xử lý trung tâm |
| **CSV** | Comma-Separated Values | Định dạng tệp văn bản lưu dữ liệu bảng phân cách bằng dấu phẩy |
| **DI** | Dependency Injection | Kỹ thuật tiêm phụ thuộc (triển khai qua thư viện VContainer) |
| **DPI** | Dots Per Inch | Mật độ điểm ảnh trên mỗi inch màn hình |
| **FSM** | Finite State Machine | Máy trạng thái hữu hạn |
| **GDD** | Game Design Document | Tài liệu thiết kế trò chơi |
| **GOAP** | Goal-Oriented Action Planning | Lập kế hoạch hành động hướng mục tiêu |
| **HFSM** | Hierarchical Finite State Machine | Máy trạng thái hữu hạn phân cấp |
| **HUD** | Heads-Up Display | Giao diện hiển thị thông tin trực tiếp trên màn hình trận đấu |
| **LOC** | Lines of Code | Số dòng mã nguồn thực tế (không tính dòng trống và dòng chú thích) |
| **LOS** | Line of Sight | Đường nhìn thẳng không bị vật cản địa hình che khuất |
| **NavMesh** | Navigation Mesh | Lưới đa giác lồi biểu diễn bề mặt có thể di chuyển trong không gian 3D |
| **NPC** | Non-Player Character | Nhân vật trong trò chơi do máy tính tự động điều khiển |
| **RVO** | Reciprocal Velocity Obstacles | Thuật toán tránh va chạm cục bộ giữa các tác tử đang di chuyển |
| **URP** | Universal Render Pipeline | Quy trình kết xuất đồ họa đa nền tảng của Unity |

---

## LỜI MỞ ĐẦU

**Đề tài:** *“Nghiên cứu Behavior Tree thích ứng cho điều khiển hành vi NPC trong game đuổi bắt”*.

### 1. Lý do chọn đề tài

Trong các trò chơi hành động và đuổi bắt nhiều thành viên (multi-agent chase games), nhân vật máy (Non-Player Character – NPC) đóng vai trò quyết định đến nhịp độ, tính kịch tính và giá trị chơi lại của trò chơi. Đặc biệt, đối với thể loại đuổi bắt bất đối xứng (asymmetric chase game) — nơi hai phe có tốc độ, tầm nhìn, bộ kỹ năng và mục tiêu chiến thắng hoàn toàn trái ngược nhau — hệ thống AI không chỉ cần điều khiển các NPC đối thủ rượt đuổi hoặc lẩn trốn thông minh, mà còn phải điều khiển các NPC đồng đội phối hợp nhịp nhàng cùng người chơi trong một không gian 3D có nhiều chướng ngại vật.

Cách tiếp cận truyền thống khi lập trình AI cho NPC thường dựa vào các câu lệnh điều kiện rẽ nhánh cứng (`if-else` / `switch-case`) hoặc Máy trạng thái hữu hạn (*Finite State Machine – FSM*). Khi số lượng hành vi còn ít (chẳng hạn chỉ có *Đứng yên* và *Đuổi theo*), FSM rất dễ cài đặt. Tuy nhiên, khi trò chơi yêu cầu NPC có chiều sâu chiến thuật cao hơn — như phe Đi săn biết *Bắn tầm xa*, *Rượt đuổi kết hợp tăng tốc*, *Lùng sục khu vực quanh vị trí mất dấu* và *Đi tuần*; hay phe Chạy trốn biết *Tìm chỗ ẩn nấp khuất tầm nhìn sau vật cản*, *Chạy trốn đa góc tránh kẹt tường*, *Kích hoạt phân thân mồi nhử* và *Đi dạo* — số lượng chuyển tiếp trạng thái giữa $N$ hành vi trong FSM tăng lên theo bậc hai $\mathcal{O}(N^2)$. Sự bùng nổ tổ hợp này làm mã nguồn trở nên chằng chịt, khó kiểm soát lỗi dao động trạng thái (*state thrashing*) và rất tốn công sức mỗi khi muốn bổ sung một hành vi mới.

Cây hành vi (*Behavior Tree – BT*) ra đời như một giải pháp kiến trúc hiện đại giúp khắc phục triệt để hạn chế trên bằng cách tổ chức logic ra quyết định thành một cấu trúc cây phân cấp có thứ tự ưu tiên rõ ràng, tách biệt hoàn toàn dữ liệu nhận thức trên bộ nhớ chia sẻ (*Blackboard*) khỏi các nút điều hướng và nút hành động. Bên cạnh đó, nếu kết hợp với kiến trúc tách biệt **Bộ não – Thân xác (*Brain – Body Separation*)** và cơ chế **Di chuyển lai (*Hybrid Movement*)**, cùng một thực thể nhân vật duy nhất có thể thích ứng linh hoạt với cả điều khiển của người chơi lẫn bộ não AI ngay trong lúc chạy (*runtime*).

Tuy nhiên, trong thực tế phát triển game bằng Unity C#, việc lựa chọn biến thể kỹ thuật nào của Behavior Tree (giữa cơ chế duyệt tuần hoàn *Tick-based / Polling BT* và cơ chế hướng sự kiện *Event-Driven BT*), cũng như việc chứng minh bằng số liệu định lượng xem Behavior Tree ưu việt hơn FSM cụ thể ở những khía cạnh nào (tốc độ thực thi, dung lượng mã, chi phí mở rộng hành vi hay kết quả trận đấu) thường chỉ dừng ở lập luận lý thuyết định tính. Xuất phát từ nhu cầu đó, nhóm lựa chọn đề tài **“Nghiên cứu Behavior Tree thích ứng cho điều khiển hành vi NPC trong game đuổi bắt”**, đồng thời tự xây dựng tựa game đuổi bắt 3D bất đối xứng 4v4 **ChaseGame** cùng một khung thực nghiệm đối chứng định lượng giữa BT và FSM để kiểm nghiệm toàn diện các kết quả nghiên cứu.

### 2. Mục đích nghiên cứu

Mục đích của đề tài là nghiên cứu cơ sở lý thuyết, phân loại các biến thể kỹ thuật của Behavior Tree, từ đó thiết kế và xây dựng một hệ thống AI điều khiển hành vi NPC linh hoạt, hiệu năng cao cho game đuổi bắt 3D bất đối xứng, đồng thời kiểm chứng định lượng hiệu quả của kiến trúc này so với kiến trúc Máy trạng thái hữu hạn (FSM). Cụ thể, đề tài hướng tới năm mục tiêu sau:

1. **Xây dựng hoàn chỉnh tựa game đuổi bắt 3D bất đối xứng 4v4 (*ChaseGame*)** trên Unity 6 (URP) với đầy đủ bản đồ 3D có chướng ngại vật, vòng đời trận đấu (mở thẻ vai trò, chạy trước 10 giây, săn đuổi 90 giây), bộ kỹ năng hai phe, lồng giam vật lý tại chỗ và giao diện điều khiển cảm ứng/máy tính, làm môi trường thực nghiệm chuẩn hóa.
2. **Thiết kế kiến trúc thích ứng hai tầng cho thực thể nhân vật:** Tách biệt hoàn toàn **Brain** (bộ não ra quyết định) và **Body** (thân xác thực thi), kết hợp cơ chế **Hybrid Movement** có hai chế độ hoạt động (**Mode Direction** nhận vector hướng từ người chơi và **Mode Agent** nhận đường đi `NavMesh` cho NPC), cho phép một Prefab nhân vật duy nhất thích ứng với cả người chơi, NPC thường và phân thân mồi nhử ngay lúc runtime.
3. **Nghiên cứu, lựa chọn và xây dựng lõi Behavior Tree Engine theo cơ chế thực thi Tick-based / Polling BT có điều tiết nhịp (*Throttled & Desynchronized Polling*):** Thiết kế bộ thư viện BT thuần C# kết hợp bộ nhớ `Blackboard` và hệ thống cảm biến thị giác `Sensor` có khả năng kiểm tra đường nhìn thẳng (`Line-of-Sight Raycast`), khóa mục tiêu có độ bám dính (*Target Stickiness*) và chống giật trạng thái ở rìa vùng đe dọa (*Flee Hysteresis*).
4. **Thiết kế cây hành vi chiến thuật thích ứng cho hai phe đối kháng:** Phe Đi săn (`ChaserAIBrain`) có khả năng bắn đạn trứng, rượt đuổi kèm tăng tốc, lùng sục theo cụm điểm quanh vị trí mất dấu và tuần tra có định hướng; phe Chạy trốn (`RunnerAIBrain`) có khả năng tìm điểm ẩn nấp sau vật cản khuất tầm nhìn đối phương, quét 7 góc chạy trốn trên `NavMesh`, sử dụng kỹ năng tăng tốc và tạo phân thân AI độc lập đánh lạc hướng.
5. **Thực nghiệm đối chứng định tính và định lượng giữa Behavior Tree và FSM:** Xây dựng phiên bản FSM tương đương hành vi 100% cho cả hai phe (`ChaserFsmBrain`, `RunnerFsmBrain`) trên cùng nền tảng cảm biến và hành động, từ đó đo đạc và so sánh trên 240 trận mô phỏng tự động, đo chi phí mở rộng mã nguồn khi thêm hành vi mới và khảo sát quy luật tăng trưởng cấu trúc / thời gian chọn nhánh từ $N = 2$ đến $N = 10$ hành vi.

### 3. Đối tượng và phạm vi nghiên cứu

#### 3.1. Đối tượng nghiên cứu
- Kiến trúc Cây hành vi (*Behavior Tree – BT*) và các biến thể kỹ thuật của BT theo 4 tiêu chí: cơ chế thực thi (*Tick-based / Polling BT* so với *Event-Driven BT*), logic chọn nhánh (*Priority / Deterministic BT*), kiến trúc dữ liệu bộ nhớ (*Instanced Tree* kết hợp *Stateless Nodes* & *Blackboard*) và cấu trúc đồ thị.
- **Định nghĩa rõ tính "Thích ứng" (*Adaptive*) trong khuôn khổ đề tài:** Thuật ngữ *"Behavior Tree thích ứng"* trong tên đề tài không chỉ các mô hình tự học máy (*Machine Learning / Reinforcement Learning*) hay tự biến đổi cấu trúc nút lúc chạy, mà được định nghĩa tường minh ở **hai tầng kiến trúc và chiến thuật**:
  1. *Thích ứng thực thể ở tầng Kiến trúc (Entity-Level Adaptation):* Nhờ sự tách biệt **Brain – Body** và cơ chế **Hybrid Movement** (`Mode.Direction` và `Mode.Agent`), cùng một thực thể thân xác nhân vật (`Character` Prefab) có khả năng thích ứng linh hoạt ngay lúc chạy (*runtime*) với nhiều bộ điều khiển khác nhau: Người chơi (`PlayerBrain`), NPC điều khiển bằng Behavior Tree, NPC điều khiển bằng FSM và Phân thân mồi nhử (`Decoy`).
  2. *Thích ứng ngữ cảnh thời gian thực ở tầng Chiến thuật (Context-Adaptive Behavior):* Dù cây hành vi sử dụng thứ tự ưu tiên tất định (*Priority / Deterministic BT*), việc kết hợp bộ nhớ động `Blackboard` với các thuật toán nhận thức không gian (`Target Stickiness`, `Flee Hysteresis`, `Cover Point Sampling`, `Multi-angle Flee`, `Search Sweep`) giúp NPC tự động thích ứng hành vi liên tục theo biến động địa hình và tình huống trận đấu (tự chuyển từ truy đuổi sang lùng sục 4 hướng khi mất dấu sau tường; tự chọn giữa ẩn nấp sau vật cản khuất tầm nhìn hoặc rẽ 7 góc thoát hiểm khi bị dồn vào góc bản đồ).
- Kiến trúc Máy trạng thái hữu hạn (*Finite State Machine – FSM*) dùng làm đối chứng khoa học về độ phức tạp cấu trúc $\mathcal{O}(N^2)$, chi phí thời gian chọn nhánh và chi phí bảo trì/mở rộng.
- Các thuật toán nhận thức không gian 3D và điều hướng chuyển động cho NPC: kiểm tra tầm nhìn `Raycast` xuyên đồng đội, thuật toán bám dính mục tiêu (*Stickiness*), độ trễ trạng thái (*Hysteresis*), tìm điểm ẩn nấp (*Cover Sampling*), quét điểm lùng sục (*Search Sweep*), và điều khiển chuyển động lai giữa `NavMeshAgent` và `CharacterController`.
- Trò chơi thực nghiệm **ChaseGame** (4 Chaser đối đầu 4 Runner).

#### 3.2. Phạm vi nghiên cứu
- **Trong phạm vi đề tài:**
  - Trò chơi 3D một người chơi kết hợp 7 NPC tự động (hoặc chế độ mô phỏng 8 NPC hoàn toàn tự động), chạy ngoại tuyến trên nền tảng Unity 6 (URP) bằng ngôn ngữ C#, hỗ trợ điều khiển trên cả thiết bị di động (joystick ảo + vùng cảm ứng xoay camera orbit) và máy tính (chuột + bàn phím).
  - Cài đặt lõi **Tick-based / Polling Behavior Tree** thuần C# sử dụng cú pháp hàm ủy quyền (*delegate-based leaf nodes*), vận hành ở tần số quyết định cố định có lệch pha ngẫu nhiên (`TickRateHz = 8 Hz`).
  - Cài đặt song song hệ thống FSM bảng chuyển tiếp tường minh (`StateMachine`, `FsmTransition`) cho cả hai phe để thực hiện so sánh thực nghiệm có kiểm soát (chỉ thay đổi duy nhất tầng ra quyết định, giữ nguyên 100% tầng cảm biến, hành động và vật lý).
  - Kiểm chứng qua 3 tầng: Kiểm thử đơn vị (*EditMode Unit Tests*), Kiểm thử kịch bản tình huống (*PlayMode Scenario Tests*), và Mô phỏng thống kê quy mô lớn (240 trận đấu + chuỗi mô hình tổng hợp $N = 2\dots 10$ hành vi).
- **Ngoài phạm vi đề tài:**
  - Chế độ nhiều người chơi qua mạng (Multiplayer Networking) và đồng bộ trạng thái AI qua máy chủ.
  - Các mô hình học máy hoặc học tăng cường sâu (*Deep Reinforcement Learning / Unity ML-Agents*) để huấn luyện chính sách di chuyển.
  - Công cụ kéo thả đồ họa (*Visual Node Graph Editor*) để vẽ cây hành vi bằng giao diện cửa sổ riêng (đề tài tập trung vào kiến trúc mã nguồn C# dạng khai báo hàm – *Code-driven Declarative BT* để tối ưu hiệu năng và kiểm soát chặt việc đo đạc `git diff` / `LOC`).

### 4. Phương pháp nghiên cứu

Đề tài kết hợp bốn nhóm phương pháp nghiên cứu bổ trợ lẫn nhau:

1. **Nghiên cứu tài liệu và phân loại lý thuyết:** Khảo sát các tài liệu kinh điển về Trí tuệ nhân tạo trong trò chơi (Millington & Funge [1], Colledanchise & Ögren [2], Yannakakis & Togelius [3]), hệ thống hóa 4 tiêu chí phân loại Behavior Tree và thiết lập bộ tiêu chí định tính – định lượng để so sánh *Tick-based BT* với *Event-Driven BT*, cũng như *Behavior Tree* với *Finite State Machine*.
2. **Phân tích và thiết kế hệ thống hướng module:** Áp dụng nguyên lý tách biệt trách nhiệm (*Separation of Concerns*) và tiêm phụ thuộc (*Dependency Injection* qua `VContainer`) để chia trò chơi thành các phân hệ độc lập: Thân xác vật lý (`Characters`), Bộ não điều khiển (`Brains` & `AI`), Kỹ năng (`Abilities`), Vòng đời trận đấu (`Match`) và Hạ tầng khởi tạo (`Infrastructure`). Việc tách thư viện hành động dùng chung (`AIActions`, `ChaserActions`, `RunnerActions`) khỏi cấu trúc ra quyết định đảm bảo phép so sánh giữa BT và FSM không bị nhiễu bởi yếu tố ngoại lai.
3. **Mô hình hóa toán học và hình học không gian:** Xây dựng các công thức toán học tường minh cho việc chấm điểm ưu tiên mục tiêu có trọng số bám dính, công thức ngưỡng trễ kép (*hysteresis*) chống dao động trạng thái, thuật toán nội suy cầu (`Vector3.Slerp`) lọc nhiễu hướng đi từ `NavMeshAgent`, và các thuật toán lấy mẫu hình học trên mặt phẳng `NavMesh` (quét đa góc chạy trốn, quét tia tìm điểm khuất tầm nhìn sau chướng ngại vật).
4. **Thực nghiệm đối chứng có kiểm soát và phân tích thống kê:**
   - Phát triển theo hướng kiểm thử dẫn dắt (*Test-Driven Development*): viết các bộ Unit Test trong EditMode và Scenario Test trong PlayMode chạy chung cho cả BT và FSM để chứng minh tính tương đương hành vi trước khi đo hiệu năng.
   - Thực hiện thí nghiệm mở rộng (*Extension Experiment*): bổ sung cùng một hành vi mới vào từng bộ não trong các commit độc lập để đo chính xác số node/chuyển tiếp tăng thêm và số dòng mã nguồn thực tế (`LOC`).
   - Mô phỏng tự động 240 trận đấu (4 cặp đấu $\times$ 30 trận ở cả hai giai đoạn trước và sau mở rộng) và dùng công cụ thống kê Python để phân tích khoảng tin cậy Wilson 95%, kiểm định chính xác Fisher (*Fisher's exact test*), biểu đồ hộp (*Boxplot*) và đo thời gian chọn nhánh ở cấp độ nanosecond (`ns/tick`).

### 5. Ý nghĩa khoa học và thực tiễn

- **Về mặt khoa học:** Đề tài không chỉ dừng lại ở việc áp dụng Behavior Tree vào một trò chơi cụ thể, mà còn hệ thống hóa rõ ràng các biến thể kỹ thuật của BT theo 4 tiêu chí cốt lõi, làm sáng tỏ sự đánh đổi giữa **Tick-based / Polling BT** và **Event-Driven BT** dưới góc nhìn dữ liệu không gian liên tục. Đặc biệt, thông qua thí nghiệm mở rộng có kiểm soát và mô hình chuỗi tăng dần `PriorityModel` ($N = 2\dots 10$), đề tài cung cấp bộ bằng chứng thực nghiệm định lượng sắc bén chứng minh quy luật tăng trưởng tuyến tính $3N - 1$ của BT so với quy luật bậc hai $N(N - 1)$ của FSM, cũng như chỉ rõ sự khác biệt về nơi lưu trữ trạng thái nhớ giữa hai kiến trúc.
- **Về mặt thực tiễn:** Sản phẩm của đề tài là một tựa game đuổi bắt 3D hoàn chỉnh cùng một bộ khung (*framework*) AI NPC nhẹ, minh bạch, không phụ thuộc plugin trả phí bên thứ ba và tiêu tốn chưa tới $0,035\text{ ms}$ mỗi nhịp quyết định. Kiến trúc tách biệt **Brain – Body** kết hợp **Hybrid Movement** và các thuật toán chống giật trạng thái (*Stickiness*, *Hysteresis*, *Multi-angle Flee*, *Cover Search*) có thể tái sử dụng trực tiếp cho nhiều thể loại game hành động, sinh tồn hoặc chiến thuật thời gian thực trên thiết bị di động.

### 6. Bố cục báo cáo

Ngoài Lời mở đầu, Kết luận và Tài liệu tham khảo, nội dung chính của báo cáo được chia thành bốn phần:
- **Phần 1 – Tổng quan lý thuyết:** Trình bày bối cảnh thể loại game đuổi bắt bất đối xứng và yêu cầu đối với AI NPC; lý thuyết về tác tử thông minh (*Sense–Think–Act*), tìm đường trên lưới điều hướng `NavMesh`, hành vi lái và nhận thức thị giác; định nghĩa các khái niệm nền tảng (FSM, BT, Blackboard, Brain–Body, Hybrid Movement) và các công cụ, mẫu thiết kế sử dụng.
- **Phần 2 – Nghiên cứu về kiến trúc Behavior Tree và hệ thống điều khiển hành vi NPC:** Khảo sát các kiến trúc ra quyết định và so sánh sâu cả về định tính lẫn định lượng giữa **Behavior Tree** với **FSM**; phân loại 4 tiêu chí kỹ thuật của BT và so sánh trực tiếp giữa **Tick-based / Polling BT** với **Event-Driven BT** để chốt phương án kỹ thuật; nghiên cứu các thuật toán nhận thức thị giác, chống dao động trạng thái và chọn hướng chiến thuật trên `NavMesh`.
- **Phần 3 – Thiết kế và xây dựng hệ thống game & AI NPC:** Trình bày thiết kế trò chơi *ChaseGame* dưới dạng tài liệu thiết kế game (GDD) cùng chi tiết cài đặt các phân hệ thân xác, di chuyển lai, camera orbit, bộ ba kỹ năng, lồng giam vật lý và vòng đời trận đấu; trình bày chi tiết thiết kế và cài đặt lõi **Tick-based Behavior Tree Engine**, `Blackboard`, `Sensor`, cây hành vi của `ChaserAIBrain`, `RunnerAIBrain` và bộ máy `FsmBrain` đối chứng.
- **Phần 4 – Đánh giá kết quả:** Tổng hợp kết quả xây dựng sản phẩm, kết quả kiểm thử tính đúng đắn (EditMode và PlayMode Scenario Tests), phân tích toàn diện dữ liệu thực nghiệm so sánh BT và FSM (240 trận mô phỏng, chi phí mở rộng hành vi, chuỗi tăng dần $N = 2\dots 10$), đối chiếu với mục tiêu nghiên cứu, chỉ ra hạn chế và hướng phát triển.

---

## PHẦN 1: TỔNG QUAN LÝ THUYẾT

Phần này trình bày nền tảng lý thuyết của đề tài ở mức khách quan: đặc trưng của thể loại game đuổi bắt bất đối xứng và bài toán điều khiển NPC; các lý thuyết về nhận thức môi trường và điều hướng chuyển động trong không gian 3D; các khái niệm kiến trúc xuyên suốt báo cáo và công cụ phát triển được sử dụng. Việc phân tích, đặt lên bàn cân so sánh giữa các phương pháp AI được trình bày ở Phần 2, còn cách thiết kế và cài đặt cụ thể trong mã nguồn của game được trình bày ở Phần 3.

### 1.1. Thể loại game đuổi bắt bất đối xứng và bài toán điều khiển NPC

Trong các trò chơi hành động thời gian thực, chất lượng của hệ thống nhân vật máy (NPC) quyết định trực tiếp việc thế giới ảo có sống động và mang lại thử thách hợp lý cho người chơi hay không. Mục này trình bày bối cảnh của thể loại game đuổi bắt bất đối xứng và những thách thức kỹ thuật đặt ra cho hệ thống điều khiển NPC.

#### 1.1.1. Đặc trưng của thể loại game hành động đuổi bắt bất đối xứng
Game đuổi bắt bất đối xứng (*Asymmetric Chase Game*, tiêu biểu như *Dead by Daylight*, *Identity V*, hay các chế độ *Tag / Hide-and-Seek* trong *Propnight*, *Among Us*) là thể loại trò chơi đối kháng mà trong đó các phe tham gia không khởi đầu với thông số, kỹ năng hay điều kiện chiến thắng giống nhau. Thay vì đối đầu trực diện bằng hỏa lực ngang bằng, trò chơi chia các nhân vật thành hai vai trò đối lập:
- **Phe Đi săn (Chaser / Hunter):** Sở hữu khả năng tấn công hoặc bắt giữ để loại đối phương khỏi vòng chiến đấu, nhưng thường bị giới hạn về tốc độ di chuyển cơ bản, tầm tấn công, thời gian hồi chiêu hoặc bị khóa xuất phát ở đầu trận. Mục tiêu của phe Đi săn là truy tìm và bắt giữ toàn bộ thành viên phe kia trước khi hết giờ.
- **Phe Chạy trốn (Runner / Survivor):** Không có khả năng tấn công ngược lại phe Đi săn, nhưng được bù đắp bằng lợi thế tốc độ cơ bản cao hơn, thời gian chạy trốn trước (*head-start*) và bộ kỹ năng thiên về cơ động hoặc đánh lạc hướng (tăng tốc, tạo mồi nhử, lợi dụng địa hình khuất tầm nhìn). Mục tiêu của phe Chạy trốn là sinh tồn cho tới khi đồng hồ trận đấu kết thúc.

Sự bất đối xứng này tạo ra hai lối tư duy chiến thuật hoàn toàn khác biệt trên cùng một bản đồ: phe Đi săn phải tối ưu hóa việc thu hẹp khoảng cách, đón đầu và kiểm soát không gian khi mất dấu; trong khi phe Chạy trốn phải liên tục đánh giá khoảng cách đe dọa, tìm vật cản che chắn đường nhìn và chọn thời điểm kích hoạt kỹ năng thoát thân.

#### 1.1.2. Vai trò của NPC đồng đội và NPC đối thủ trong trải nghiệm người chơi đơn
Khi chuyển thể lối chơi đuổi bắt nhiều thành viên (ví dụ quy mô 4 đấu 4 – tổng cộng 8 nhân vật trên sân) sang môi trường một người chơi ngoại tuyến trên thiết bị di động hoặc máy tính, chỉ có duy nhất 1 nhân vật do người chơi điều khiển, còn 7 nhân vật còn lại hoàn toàn do AI đảm nhiệm. Khi người chơi được phân ngẫu nhiên vào một trong hai phe ở đầu trận, các NPC phải đảm đương đồng thời hai vai trò:
- **NPC đối thủ (4 nhân vật phe đối diện):** Tạo ra áp lực thử thách thực sự. Nếu người chơi là Runner, 4 NPC Chaser phải biết truy đuổi ráo riết, bắn chính xác khi vào tầm và không bỏ cuộc ngay khi người chơi vừa khuất sau góc tường. Ngược lại, nếu người chơi là Chaser, 4 NPC Runner phải biết tản ra ẩn nấp, rẽ hướng linh hoạt khi bị dồn vào góc bản đồ và tung kỹ năng mồi nhử đúng lúc.
- **NPC đồng đội (3 nhân vật cùng phe với người chơi):** Hoạt động tự chủ và nhất quán với luật chơi của phe mình để cùng người chơi hoàn thành mục tiêu chung của đội, tránh tình trạng người chơi phải "gánh" toàn bộ trận đấu hoặc cảm thấy đồng đội máy đứng yên vô tác dụng.

#### 1.1.3. Yêu cầu kỹ thuật đối với hệ thống AI trong môi trường 3D thời gian thực
Khác với game chiến thuật theo lượt hay game giải đố tĩnh — nơi trạng thái bàn chơi chỉ thay đổi khi người chơi thực hiện một nước đi — game đuổi bắt 3D diễn ra trong không gian liên tục theo thời gian thực. Vị trí $(x, y, z)$, góc xoay và đường nhìn giữa 8 nhân vật biến thiên ở từng khung hình (60–120 lần mỗi giây). Do đó, hệ thống AI điều khiển NPC phải thỏa mãn bốn yêu cầu kỹ thuật cốt lõi:
1. **Độ phản hồi cao (Reactivity):** Khi một mối đe dọa bất ngờ xuất hiện trong tầm nhìn hoặc mục tiêu vừa bước vào tầm bắn, NPC phải chuyển đổi hành vi kịp thời, không bị trễ nhịp hay đứng khựng lại.
2. **Chuyển động mượt và ổn định trạng thái (Temporal Coherence & Stability):** NPC không được rơi vào hiện tượng giật cục hướng đi, quay đầu $180^\circ$ liên tục khi đi tuần, đổi mục tiêu qua lại mỗi khung hình khi hai đối thủ đứng cách đều nhau (*target flickering*), hoặc dao động liên tục giữa trạng thái chạy trốn và đi dạo ở rìa bán kính đe dọa (*state thrashing*).
3. **Tính mô-đun và khả năng mở rộng (Modularity & Scalability):** Kiến trúc AI phải cho phép người phát triển thêm, bớt hoặc sắp xếp lại thứ tự ưu tiên của các hành vi chiến thuật (như thêm hành vi lùng sục hay ẩn nấp) mà không làm vỡ cấu trúc của các hành vi đã chạy ổn định.
4. **Hiệu năng tính toán nhẹ (Low CPU & Memory Footprint):** Với 7–8 NPC cùng hoạt động đồng thời cùng hệ thống vật lý (`CharacterController`), tìm đường (`NavMesh`) và hoạt ảnh (`Animator`), phần ra quyết định và cảm biến của AI không được gây ra hiện tượng tụt khung hình đột ngột (*CPU spike*) hoặc cấp phát bộ nhớ rác liên tục gây giật hình (*Garbage Collection stutter*).

### 1.2. Lý thuyết về điều khiển chuyển động và nhận thức môi trường của tác tử

Để một NPC có thể tự hành trong không gian 3D, hệ thống AI cần giải quyết bài toán tác tử (*Agent*) tương tác với môi trường thông qua nhận thức thị giác và điều hướng vật lý. Mục này trình bày các mô hình lý thuyết làm cơ sở cho việc thiết kế hệ thống cảm biến và di chuyển của NPC.

#### 1.2.1. Mô hình tác tử thông minh: Chu trình Cảm nhận – Suy nghĩ – Hành động (Sense – Think – Act)
Theo Russell & Norvig và Millington & Funge [1], một tác tử tự hành trong trò chơi điện tử hoạt động theo chu trình khép kín ba bước lặp đi lặp lại theo thời gian (Hình 1.1):
1. **Cảm nhận (Sense / Perception):** Thu thập thông tin từ thế giới trò chơi thông qua các bộ cảm biến ảo (vị trí bản thân, danh sách đối phương còn tự do, khoảng cách Euclid, kiểm tra tia nhìn `Raycast` qua vật cản địa hình) rồi ghi kết quả đã chắt lọc vào bộ nhớ làm việc.
2. **Suy nghĩ (Think / Decision Making):** Bộ não AI (như Behavior Tree hoặc FSM) đọc dữ liệu từ bộ nhớ làm việc, đánh giá các điều kiện chiến thuật và lựa chọn hành vi phù hợp nhất tại thời điểm đó (ví dụ: *Bắn*, *Đuổi*, *Lùng sục* hay *Tuần tra*).
3. **Hành động (Act / Execution):** Chuyển quyết định thành các lệnh điều khiển thân xác vật lý trong không gian 3D (đặt tọa độ đích cho bộ tìm đường, xoay mặt về hướng mục tiêu, kích hoạt kỹ năng hoặc phát hoạt ảnh).

```mermaid
flowchart LR
    ENV[("Môi trường Game 3D<br/>(Bản đồ, Vật cản, Đội hình 4v4)")]
    SENSE["1. CẢM NHẬN (Sense)<br/>Quét bán kính tầm nhìn,<br/>Raycast LOS, Lọc mục tiêu"]
    THINK["2. SUY NGHĨ (Think)<br/>Đọc Blackboard & Duyệt<br/>Cây hành vi (Behavior Tree)"]
    ACT["3. HÀNH ĐỘNG (Act)<br/>Điều hướng NavMesh,<br/>CharacterController & Kỹ năng"]

    ENV -->|"Trạng thái vật lý"| SENSE
    SENSE -->|"Cập nhật dữ liệu<br/>vào Blackboard"| THINK
    THINK -->|"Chọn nhánh hành vi<br/>(MoveTo / UseAbility)"| ACT
    ACT -->|"Thay đổi vị trí &<br/>trạng thái thế giới"| ENV

    style SENSE fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style THINK fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style ACT fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
```
*Hình 1.1. Chu trình Cảm nhận – Suy nghĩ – Hành động (Sense – Think – Act) của tác tử NPC trong game thời gian thực*

Một nguyên lý quan trọng trong kiến trúc Game AI hiện đại là **tách biệt tần số thực thi giữa khâu Suy nghĩ và khâu Hành động**: khâu *Hành động* (tính vận tốc, di chuyển khung xương, xử lý va chạm vật lý) buộc phải chạy ở mọi khung hình (`Update` 60–120 Hz) để hình ảnh mượt mà; nhưng khâu *Cảm nhận* và *Suy nghĩ* chỉ cần chạy ở một tần số thấp hơn cố định (ví dụ 5–10 Hz, tức mỗi $0,1 - 0,2$ giây một lần). Sự phân tách này giúp tiết kiệm tới hơn 85% chi phí CPU của AI mà người chơi hoàn toàn không nhận ra độ trễ.

#### 1.2.2. Lý thuyết hành vi lái (Steering Behaviors) và tránh vật cản cục bộ (RVO)
Craig Reynolds [4] đặt nền móng cho chuyển động tự nhiên của các nhân vật tự hành bằng mô hình phân tầng chuyển động gồm ba lớp:
- **Tầng Chiến lược (Action Selection):** Quyết định mục tiêu tổng thể (đi tới đâu, trốn ai) — do Behavior Tree hoặc FSM đảm nhiệm.
- **Tầng Điều hướng & Lái (Steering & Pathfinding):** Tính toán đường đi vòng qua chướng ngại vật tĩnh và sinh ra vector vận tốc mong muốn (*desired velocity*) cho từng bước di chuyển, bao gồm các hành vi cơ bản như *Seek* (tiến về đích), *Flee* (chạy ngược hướng đe dọa), *Wander* (đi dạo ngẫu nhiên có giữ hướng quán tính) và *Hide* (tìm điểm khuất sau vật cản).
- **Tầng Vận động (Locomotion):** Chuyển vector vận tốc thành dịch chuyển vật lý thực tế, áp dụng trọng lực, tốc độ xoay thân tối đa và đồng bộ với hoạt ảnh bước chạy.

Khi nhiều NPC cùng di chuyển trên các hành lang hẹp, thuật toán tránh va chạm cục bộ *Reciprocal Velocity Obstacles (RVO)* [9] được tích hợp trong các bộ điều hướng (như `NavMeshAgent`) để tự động điều chỉnh nhẹ vector vận tốc của từng tác tử nhằm tránh đâm xuyên vào nhau. Tuy nhiên, RVO thường sinh ra các dao động góc tần số cao khi hai tác tử lách qua nhau; do đó tầng Vận động cần có bộ lọc làm mượt hướng đi (như nội suy cầu `Slerp`) trước khi xoay thân nhân vật.

#### 1.2.3. Biểu diễn không gian 3D bằng lưới điều hướng (NavMesh) và tìm đường ngắn nhất
Để NPC có thể tìm đường đi vòng qua tường, hàng rào và các tòa nhà trong bản đồ 3D phức tạp, không gian mặt đất không được biểu diễn bằng lưới ô vuông 2D đắt đỏ mà được trừu tượng hóa thành **Lưới điều hướng (*Navigation Mesh – NavMesh*)** [10]. `NavMesh` là một đồ thị gồm các đa giác lồi (*convex polygons*) nối liền nhau biểu diễn toàn bộ vùng bề mặt phẳng mà nhân vật có thể bước đi mà không va vào vật cản tĩnh.
- Vì mọi đa giác trong `NavMesh` đều là đa giác lồi, hai điểm bất kỳ nằm trong cùng một đa giác luôn có thể đi thẳng tới nhau mà không vướng tường.
- Khi NPC cần đi từ vị trí hiện tại $\mathbf{p}_{\text{start}}$ tới đích $\mathbf{p}_{\text{goal}}$, hệ thống sử dụng thuật toán tìm kiếm $A^*$ (*A-Star*) trên đồ thị các đa giác lồi để tìm chuỗi hành lang đa giác ngắn nhất, sau đó áp dụng thuật toán kéo căng dây (*Funnel / String-Pulling Algorithm*) để rút gọn chuỗi đa giác thành một đường gấp khúc ngắn nhất qua các góc tường (*waypoints*).
- Đối với các vật cản sinh ra động ngay trong trận đấu (chẳng hạn lồng giam được dựng lên tại vị trí Runner bị bắt), việc tính toán lại (*re-bake* hoặc *carve*) cấu trúc đa giác `NavMesh` liên tục sẽ gây tốn CPU; giải pháp hiệu quả là sử dụng thành phần chướng ngại vật động (`NavMeshObstacle`) ở chế độ tránh né cục bộ (*avoidance*) để các NPC tự động lách qua mà không làm biến dạng lưới `NavMesh` gốc.

#### 1.2.4. Mô hình nhận thức thị giác, kiểm tra đường nhìn thẳng (LOS Raycast) và hiện tượng dao động trạng thái
Nếu cho NPC biết trước tọa độ tuyệt đối của mọi nhân vật trên bản đồ, AI sẽ trở nên "nhìn xuyên tường" (*cheating AI*), làm mất hoàn toàn tính chiến thuật ẩn nấp của trò chơi. Vì vậy, nhận thức của NPC được mô hình hóa gần với thị giác thực tế qua hai bước lọc:
1. **Lọc theo bán kính khoảng cách phẳng (*Distance Culling*):** Chỉ xét các đối tượng nằm trong bán kính tầm nhìn $R_{\text{vision}}$ (đối với Chaser) hoặc bán kính đe dọa $R_{\text{threat}}$ (đối với Runner).
2. **Kiểm tra đường nhìn thẳng (*Line-of-Sight – LOS Raycast*):** Bắn một tia vật lý từ vị trí mắt của NPC tới ngực/mắt của mục tiêu. Mục tiêu chỉ được coi là "nhìn thấy" nếu tia này không bị chặn bởi lớp địa hình hoặc tường chắn (*Obstacle Layer*).

Trong quá trình vận hành mô hình nhận thức này theo thời gian thực, hai hiện tượng bất ổn định kinh điển thường xuất hiện:
- **Hiện tượng nhảy mục tiêu (*Target Flickering / Thrashing*):** Khi hai mục tiêu $A$ và $B$ đứng ở khoảng cách gần bằng nhau so với một Chaser, sai số vị trí chỉ vài centimet ở mỗi bước chạy sẽ làm khoảng cách $d_A$ và $d_B$ đảo thứ tự liên tục qua từng chu kỳ cảm biến. Hệ quả là Chaser quay mặt qua lại giữa $A$ và $B$, không thể đuổi dứt điểm mục tiêu nào.
- **Hiện tượng giật trạng thái ở biên (*Boundary State Thrashing*):** Khi một Runner chạy trốn khỏi Chaser và vừa bước ra khỏi ranh giới bán kính đe dọa (ví dụ $R_{\text{threat}} = 9,0\text{m}$ ở khoảng cách $9,01\text{m}$), nếu dùng chung một ngưỡng đơn, Runner sẽ lập tức tắt trạng thái *Chạy trốn* để chuyển sang *Đi dạo*; ngay nhịp sau Chaser bước tới làm khoảng cách còn $8,99\text{m}$, Runner lại bật *Chạy trốn*. Sự dao động ở ngưỡng biên này làm nhân vật khựng lại và đổi hướng liên tục.

Để triệt tiêu hai hiện tượng trên, lý thuyết điều khiển tự động sử dụng kỹ thuật **Trọng số bám dính (*Stickiness Bias*)** và **Độ trễ hai ngưỡng (*Hysteresis*)** — sẽ được mô hình hóa toán học chi tiết tại Phần 2.

#### 1.2.5. Định nghĩa “hành vi NPC tự nhiên và hiệu quả” trong game đuổi bắt
Từ các cơ sở lý thuyết trên, trong khuôn khổ đề tài này, một hệ thống hành vi NPC được đánh giá là **“tự nhiên và hiệu quả”** khi thỏa mãn bốn tiêu chí:
1. **Hợp lý về nhận thức:** NPC chỉ phản ứng với những mục tiêu nằm trong tầm nhìn và không bị tường che khuất; khi mất dấu mục tiêu sau góc khuất, NPC không lập tức "quên" ngay mà biết tiến tới vị trí nhìn thấy cuối cùng và lùng sục xung quanh.
2. **Mượt mà về chuyển động và kiên định về quyết định:** NPC di chuyển có quán tính hướng nhìn, xoay thân êm ái, kiên định bám đuổi mục tiêu đã khóa và không bị dao động trạng thái ở rìa vùng cảm biến.
3. **Linh hoạt về chiến thuật:** NPC biết tận dụng đúng vai trò và bộ kỹ năng của phe mình (Chaser biết kết hợp tăng tốc khi đuổi và bắn khi vào tầm; Runner biết ưu tiên tìm vật cản che tầm nhìn để ẩn nấp, tự rẽ hướng khi gặp tường chắn phía sau và tung phân thân đánh lạc hướng).
4. **Tối ưu về tài nguyên:** Toàn bộ quá trình cảm biến và ra quyết định của 7–8 NPC diễn ra ổn định ở tần số cố định mà không ảnh hưởng đến tốc độ khung hình của trò chơi.

### 1.3. Các khái niệm nền tảng về kiến trúc ra quyết định trong Game AI

Mục này định nghĩa các khái niệm kiến trúc cốt lõi được sử dụng xuyên suốt báo cáo để thống nhất thuật ngữ trước khi đi vào phân tích so sánh ở Phần 2.

#### 1.3.1. Máy trạng thái hữu hạn (Finite State Machine – FSM)
Máy trạng thái hữu hạn (FSM) là mô hình tính toán trừu tượng gồm một tập hữu hạn các trạng thái $S = \{s_1, s_2, \dots, s_N\}$, trong đó tại mỗi thời điểm tác tử chỉ ở đúng một trạng thái hiện hành (*current state*). Mỗi trạng thái định nghĩa hành vi được thực thi khi tác tử bước vào (`Enter`), duy trì ở mỗi nhịp (`Tick`) và rời khỏi (`Exit`) trạng thái đó. Việc chuyển đổi từ trạng thái nguồn $s_i$ sang trạng thái đích $s_j$ được quyết định bởi một tập các chuyển tiếp có điều kiện (*transitions*): $(s_i, \text{Condition}_{i \to j}, s_j)$.

#### 1.3.2. Cây hành vi (Behavior Tree – BT)
Cây hành vi (Behavior Tree – BT) [2], [5], [6] là một đồ thị có hướng phi chu trình dạng cây (*directed rooted tree*) dùng để điều phối việc lựa chọn và thực thi hành vi của tác tử. Quá trình ra quyết định bắt đầu từ nút gốc (*Root*), phát tín hiệu nhịp thực thi (*Tick*) truyền xuống các nút con theo chiều sâu và trả ngược về một trong ba trạng thái kết quả (`NodeStatus`):
- `Success` (Thành công): Điều kiện thỏa mãn hoặc hành động đã hoàn tất.
- `Failure` (Thất bại): Điều kiện không thỏa mãn hoặc hành động không thể thực hiện.
- `Running` (Đang thực thi): Hành động đang diễn ra và cần tiếp tục ở các nhịp tiếp theo.

Các nút trong BT được chia thành hai nhóm chính: **Nút điều hướng (*Composite / Control Flow Nodes*)** như `Selector` (chọn nhánh ưu tiên theo logic HOẶC) và `Sequence` (thực thi chuỗi tuần tự theo logic VÀ), cùng **Nút lá (*Leaf Nodes*)** gồm `ConditionNode` (kiểm tra điều kiện môi trường) và `ActionNode` (gửi lệnh điều khiển nhân vật).

#### 1.3.3. Bộ nhớ chia sẻ (Blackboard) và kiến trúc tách biệt Bộ não – Thân xác (Brain – Body Separation)
- **Bộ nhớ chia sẻ (`Blackboard`):** Là một cấu trúc dữ liệu trung tâm của từng NPC đóng vai trò "bảng đen" lưu trữ toàn bộ thông tin nhận thức từ cảm biến (mục tiêu hiện tại, mối đe dọa gần nhất, thời gian hiện tại) và các biến trạng thái tạm thời. Nhờ `Blackboard`, hệ thống cảm biến (`Sensor`) và các nút trong cây hành vi hoàn toàn không phụ thuộc trực tiếp vào nhau mà chỉ đọc/ghi qua đối tượng `Blackboard`.
- **Tách biệt Bộ não – Thân xác (*Brain – Body Separation*):** Là mẫu kiến trúc chia một nhân vật trong game thành hai phần độc lập:
  - **Thân xác (`Body` / `Character`):** Quản lý mô hình 3D, va chạm vật lý, di chuyển, hoạt ảnh và danh sách kỹ năng. Thân xác không tự suy nghĩ mà chỉ cung cấp tập giao diện nhận lệnh (`Move`, `MoveTo`, `Stop`, `UseAbility`).
  - **Bộ não (`Brain` / `CharacterBrain`):** Là thành phần gắn vào thân xác lúc khởi tạo trận đấu để phát lệnh điều khiển. Nếu gắn `PlayerBrain`, nhân vật nhận lệnh từ tay cầm/cảm ứng của người chơi; nếu gắn `AIBrain` (`BehaviourTreeBrain` hoặc `FsmBrain`), nhân vật trở thành NPC tự hành.

#### 1.3.4. Hệ thống điều hướng và di chuyển lai (Hybrid Movement)
Trong Unity, nhân vật người chơi thường di chuyển bằng `CharacterController` (nhận vector vận tốc theo hướng camera, xử lý va chạm bậc thang và trọng lực chuẩn xác), trong khi NPC thường dùng `NavMeshAgent` (tự động tìm đường và dịch chuyển `Transform`). Nếu dùng hai cơ chế vật lý khác nhau cho Player và NPC, trò chơi sẽ phải duy trì hai bộ Prefab riêng biệt và hai hệ thống va chạm không đồng nhất.

**Di chuyển lai (*Hybrid Movement*)** là kỹ thuật hợp nhất cả hai vào một thành phần duy nhất: tắt quyền tự dịch chuyển vị trí/góc xoay của `NavMeshAgent` (`updatePosition = false`, `updateRotation = false`), chỉ dùng `NavMeshAgent` như một bộ tính toán đường đi ngầm để lấy vector vận tốc mong muốn (`desiredVelocity`), sau đó đưa vector này qua cùng một đường ống làm mượt, xoay góc và dịch chuyển vật lý bằng `CharacterController.Move()` giống hệt như người chơi.

#### 1.3.5. Mối quan hệ giữa các khái niệm
Các khái niệm trên kết nối thành một đường ống điều khiển thống nhất (Hình 1.2): `Sensor` thu thập trạng thái thế giới 3D rồi ghi vào `Blackboard` $\rightarrow$ `AIBrain` (vận hành bằng **Behavior Tree** hoặc **FSM**) đánh giá `Blackboard` để chọn ra hành vi tối ưu $\rightarrow$ Các hàm hành động phát lệnh xuống giao diện của `Character` (Body) $\rightarrow$ `CharacterMovement` ở chế độ **Hybrid Movement** chuyển lệnh thành chuyển động vật lý trên `NavMesh`.

```mermaid
flowchart LR
    S["Sensor<br/>(Tầm nhìn & LOS)"] -->|"Ghi dữ liệu<br/>nhận thức"| BB["Blackboard<br/>(Bộ nhớ ngữ cảnh)"]
    BB -->|"Đầu vào<br/>quyết định"| BRAIN["AIBrain<br/>(Behavior Tree / FSM)"]
    BRAIN -->|"Phát lệnh<br/>MoveTo / UseAbility"| BODY["Character (Body)<br/>(Command Gating)"]
    BODY -->|"Mode.Agent /<br/>Mode.Direction"| HM["Hybrid Movement<br/>(NavMeshAgent + CharacterController)"]

    style BB fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style BRAIN fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style HM fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
```
*Hình 1.2. Minh họa chuỗi kết nối từ Dữ liệu nhận thức (`Sensor` & `Blackboard`) qua Bộ não quyết định (`AIBrain`) tới Thân xác thực thi (`Character` & `Hybrid Movement`)*

### 1.4. Công cụ và nền tảng sử dụng

Mục này giới thiệu các công cụ, thư viện và mẫu thiết kế phần mềm được sử dụng trong đề tài. Cách áp dụng cụ thể vào mã nguồn của *ChaseGame* được trình bày tại Phần 3.

#### 1.4.1. Unity 6 và các thành phần sử dụng
Đề tài phát triển sản phẩm trên **Unity 6** (phiên bản `6000.0.72f1`) [12], tận dụng hệ sinh thái đồ họa 3D và kiểm thử tích hợp của engine:
- **Universal Render Pipeline (URP) 3D:** Quy trình kết xuất đồ họa hiện đại được tối ưu hóa cho cả thiết bị di động và máy tính, đảm bảo hiệu năng chiếu sáng và đổ bóng mượt mà cho bản đồ 3D có 8 nhân vật hoạt động cùng lúc.
- **Unity AI Navigation (`NavMesh`, `NavMeshAgent`, `NavMeshObstacle`):** Hệ thống nướng (*bake*) dữ liệu bề mặt di chuyển 3D (`Game_Map_NavMesh.asset`), cung cấp thuật toán tìm đường $A^*$ và lách vật cản động cho NPC.
- **Physics 3D (`CharacterController`, `Raycast`, `SphereCastAll`):** Xử lý va chạm vật lý của nhân vật, kiểm tra đường nhìn thẳng của cảm biến `Sensor`, chống xuyên tường cho camera orbit và quét quỹ đạo va chạm liên tục cho đạn trứng `EggProjectile`.
- **ScriptableObject:** Lưu trữ độc lập các bộ tham số cấu hình (`CharacterStats` cho tốc độ di chuyển từng phe, `AIConfig` cho bán kính tầm nhìn, tầm bắn, tần số tick, thời gian tìm kiếm và bán kính tìm chỗ nấp), cho phép tinh chỉnh cân bằng game trực tiếp trên Inspector.
- **Unity Input System & UltimateJoystick:** Thu nhận đồng thời thao tác kéo joystick ảo, vuốt vùng cảm ứng đa điểm xoay camera trên màn hình di động và phím tắt bàn phím/chuột trên máy tính.
- **Animator & BlendTree:** Điều khiển chuyển đổi mượt giữa các hoạt ảnh đứng yên, chạy theo vận tốc thực tế, dùng kỹ năng và trạng thái bị nhốt trong lồng.
- **DOTween:** Thư viện diễn hoạt chuyển động nhẹ, dùng để tạo hiệu ứng phóng to/thu nhỏ nhịp nhàng cho bộ đếm ngược `3 – 2 – 1 – READY!` và hiệu ứng lật thẻ công bố vai trò đầu trận.
- **Unity Test Framework (NUnit EditMode & PlayMode):** Khung kiểm thử tự động cho phép chạy hàng trăm bài kiểm tra đơn vị ở tốc độ cao không cần nạp cảnh (EditMode) và kiểm tra kịch bản hành vi NPC trên mặt phẳng `NavMesh` dựng lúc chạy (PlayMode).

#### 1.4.2. Ngôn ngữ C#, khung tiêm phụ thuộc VContainer và các mẫu thiết kế
Ngôn ngữ lập trình chính của dự án là **C#**. Thay vì sử dụng biến tĩnh toàn cục hay mẫu *Singleton* gây phụ thuộc chéo chặt chẽ, dự án sử dụng thư viện **VContainer** — một khung tiêm phụ thuộc (*Dependency Injection – DI*) hiệu năng cao dành riêng cho Unity — để đăng ký và lắp ráp toàn bộ các dịch vụ của trận đấu (`ITeamRoster`, `ICaptureService`, `CharacterFactory`, `SpawnManager`, `MatchController`) thông qua một `GameLifetimeScope` duy nhất. Việc dùng hàm ủy quyền (`Func<Blackboard, bool>` và `Func<Blackboard, NodeStatus>`) của C# cũng giúp khai báo các nút lá của Behavior Tree ngắn gọn, tường minh mà không cần tạo hàng chục lớp con rời rạc.

Bảng 1.1 tổng hợp các mẫu thiết kế phần mềm (*Design Patterns*) [11] được áp dụng trong dự án.

*Bảng 1.1. Các mẫu thiết kế phần mềm (Design Patterns) [11] được sử dụng trong đề tài*

| Mẫu thiết kế | Ý tưởng cốt lõi | Ứng dụng cụ thể trong dự án *ChaseGame* |
| :--- | :--- | :--- |
| **Composite** | Tổ chức các đối tượng thành cấu trúc phân cấp dạng cây, cho phép xử lý nút đơn lẻ và nhánh hợp thành đồng nhất qua một giao diện | Lõi Behavior Tree: lớp trừu tượng `Node` với phương thức `Tick(Blackboard)`, được kế thừa bởi nút điều hướng (`Selector`, `Sequence`) và nút lá (`ConditionNode`, `ActionNode`). |
| **Strategy (Brain – Body)** | Đóng gói các thuật toán/cơ chế điều khiển khác nhau và cho phép hoán đổi linh hoạt lúc chạy trên cùng một đối tượng | Một Prefab `Character` (Body) có thể được gắn `PlayerBrain`, `ChaserAIBrain`/`RunnerAIBrain` (BT) hoặc `ChaserFsmBrain`/`RunnerFsmBrain` (FSM) lúc khởi tạo trận đấu qua `BrainFactory`. |
| **Blackboard** | Các thành phần độc lập đọc và ghi dữ liệu thông qua một kho ngữ cảnh dùng chung thay vì gọi trực tiếp nhau | `Sensor` ghi mục tiêu và mối đe dọa vào `Blackboard`; các nút của cây hành vi và máy trạng thái đọc `Blackboard` để ra quyết định. |
| **State** | Đóng gói hành vi theo từng trạng thái thành đối tượng riêng và chuyển đổi qua bảng chuyển tiếp | Khung đối chứng FSM (`IFsmState`, `ActionState`, `SearchState`, `HideState`, `StateMachine`) và vòng đời giai đoạn trận đấu (`MatchPhase`). |
| **Factory & Dependency Injection** | Tách biệt logic khởi tạo và lắp ráp phụ thuộc ra khỏi lớp nghiệp vụ | `CharacterFactory`, `BrainFactory` và `GameLifetimeScope` (VContainer) khởi tạo 8 nhân vật, tiêm dịch vụ bắt giam `ICaptureService` và danh sách đội `ITeamRoster`. |
| **Adapter** | Chuyển đổi giao diện của một thư viện bên ngoài thành giao diện chuẩn của hệ thống | Giao diện `IJoystickInput` và lớp chuyển đổi `UltimateJoystickInput` giúp cô lập plugin `UltimateJoystick` (không có `.asmdef`) khỏi assembly lõi `ChaseGame`. |
| **Observer** | Phát thông báo sự kiện để các phân hệ giao tiếp lỏng lẻo | Sự kiện `OnRunnerCaught` của `ICaptureService`, `OnAbilityUsed` của `ICharacterAbilities` kích hoạt Animator và cập nhật giao diện HUD. |

#### 1.4.3. Git, Assembly Definition và công cụ tự động hóa thực nghiệm
- **Phân tách Assembly Definition (`.asmdef`):** Mã nguồn dự án được đóng gói chặt chẽ thành `ChaseGame.asmdef` (mã nguồn runtime), `ChaseGame.Tests.EditMode.asmdef` và `ChaseGame.Tests.PlayMode.asmdef`. Cách tổ chức này giúp rút ngắn thời gian biên dịch khi sửa mã và bắt buộc các lớp nghiệp vụ phải có ranh giới phụ thuộc rõ ràng để phục vụ kiểm thử tự động.
- **Công cụ tự động hóa Benchmark (`tools/benchmark/`):** Tập hợp các kịch bản Shell và Python (`run-benchmark.sh`, `run-analysis.sh`, `summarize.py` sử dụng `matplotlib`) kết nối với trình chạy mô phỏng trong Unity Editor (`BenchmarkMenu`, `BenchmarkAnalysisMenu`) để tự động chạy hàng trăm trận đấu 8 AI, thu thập tệp dữ liệu CSV, tính toán khoảng tin cậy thống kê và xuất biểu đồ PNG.

### 1.5. Tiểu kết chương

Phần 1 đã trình bày bối cảnh của thể loại game đuổi bắt bất đối xứng và bốn yêu cầu kỹ thuật đặt ra cho hệ thống AI điều khiển NPC trong không gian 3D thời gian thực. Chu trình *Sense – Think – Act*, lý thuyết tìm đường trên lưới điều hướng `NavMesh`, hành vi lái *Steering* và nhận thức thị giác `Raycast` cung cấp cơ sở để định nghĩa thế nào là hành vi NPC tự nhiên và hiệu quả. Năm khái niệm nền tảng của đề tài là **Behavior Tree (BT)**, **Finite State Machine (FSM)**, **Blackboard**, kiến trúc tách biệt **Brain – Body** và cơ chế **Hybrid Movement**; nền tảng triển khai là Unity 6, C# và VContainer DI. Bảng 1.2 tóm tắt mối liên hệ giữa các vấn đề nghiên cứu và các phần tiếp theo của báo cáo.

*Bảng 1.2. Các vấn đề nghiên cứu của đề tài, lý thuyết nền tảng và các phần phát triển tiếp theo*

| Vấn đề nghiên cứu | Lý thuyết nền tảng | Được phát triển chi tiết ở |
| :--- | :--- | :--- |
| **So sánh kiến trúc BT với FSM và các kỹ thuật AI khác** | Lý thuyết đồ thị chuyển tiếp FSM $\mathcal{O}(N^2)$ và cây phân cấp BT $\mathcal{O}(N)$ | **Phần 2 (Mục 2.1):** So sánh định tính & định lượng; **Phần 4 (Mục 4.3):** Kiểm chứng bằng 240 trận mô phỏng & chuỗi `PriorityModel` |
| **Phân loại biến thể BT và chọn cơ chế thực thi (Tick-based vs. Event-Driven)** | Lý thuyết cơ chế duyệt cây, logic chọn nhánh và kiến trúc bộ nhớ BT | **Phần 2 (Mục 2.2):** Phân tích 4 tiêu chí, so sánh Tick-based vs. Event-Driven; **Phần 3 (Mục 3.2.1–3.2.2):** Cài đặt lõi Throttled Tick $8\text{ Hz}$ |
| **Nhận thức thị giác, chống giật trạng thái và chọn hướng chiến thuật** | Chu trình *Sense–Think–Act*, `Raycast` LOS, *Steering Behaviors*, `NavMesh` | **Phần 2 (Mục 2.3):** Mô hình hóa *Stickiness*, *Hysteresis*, *Cover/Flee Sampling*; **Phần 3 (Mục 3.2.4–3.2.7):** Cài đặt trong `Sensor` và `Actions` |
| **Thích ứng thực thể cho cả Người chơi và NPC AI** | Kiến trúc **Brain – Body Separation** & **Hybrid Movement** | **Phần 3 (Mục 3.1.2–3.1.5):** Thiết kế và cài đặt `Character`, `CharacterMovement` (`Mode.Direction` / `Mode.Agent`) |
| **Môi trường trò chơi đuổi bắt 3D 4v4 thực nghiệm** | Thiết kế game bất đối xứng (GDD), Unity 6 URP, VContainer DI | **Phần 3 (Mục 3.1):** Xây dựng *ChaseGame*; **Phần 4 (Mục 4.1–4.2):** Kiểm thử sản phẩm |

Phần 2 tiếp tục với nội dung nghiên cứu trọng tâm của đề tài: khảo sát, phân loại và so sánh chuyên sâu (cả định tính lẫn định lượng) giữa Behavior Tree với FSM, cũng như giữa hai cơ chế thực thi Tick-based BT và Event-Driven BT, kết hợp các thuật toán nhận thức và chọn hướng cho NPC.

---

## PHẦN 2: NGHIÊN CỨU VỀ KIẾN TRÚC BEHAVIOR TREE VÀ HỆ THỐNG ĐIỀU KHIỂN HÀNH VI NPC

Phần này nghiên cứu sâu các bài toán cốt lõi của đề tài ở mức nguyên lý và phương pháp luận. Mục 2.1 khảo sát các kiến trúc ra quyết định cho NPC và đặt lên bàn cân so sánh toàn diện (cả về định tính lẫn định lượng) giữa **Behavior Tree (BT)** và **Finite State Machine (FSM)**. Mục 2.2 phân loại các biến thể kỹ thuật của Behavior Tree theo 4 tiêu chí cốt lõi, trong đó tập trung so sánh chuyên sâu giữa hai cơ chế thực thi **Tick-based / Polling BT** và **Event-Driven BT** để dẫn tới quyết định kiến trúc của dự án. Mục 2.3 nghiên cứu các thuật toán hình học nhận thức thị giác, chống dao động trạng thái và chọn hướng di chuyển trên `NavMesh`. Cuối mỗi mục đều có bảng tổng hợp đánh giá để chốt phương án đưa vào cài đặt ở Phần 3 và kiểm định thực nghiệm ở Phần 4.

### 2.1. Nghiên cứu và so sánh các kiến trúc ra quyết định cho NPC

#### 2.1.1. Tổng quan bài toán ra quyết định theo thứ tự ưu tiên trong game thời gian thực
Trong một trò chơi hành động đuổi bắt, tại mỗi thời điểm quyết định, một NPC đứng trước một tập hợp gồm $N$ hành vi khả dĩ $B = \{b_0, b_1, \dots, b_{N-1}\}$ được sắp xếp theo thứ tự ưu tiên chiến thuật giảm dần từ $b_0$ (cao nhất) đến $b_{N-1}$ (hành vi mặc định khi rảnh rỗi). Mỗi hành vi $b_i$ ($0 \le i < N - 1$) gắn liền với một điều kiện kích hoạt logic $C_i(\text{Blackboard}) \in \{\text{True}, \text{False}\}$.

Quy tắc ra quyết định tổng quát của bài toán là: **Tại mỗi nhịp suy nghĩ, hệ thống phải chọn và thực thi hành vi $b_i$ có độ ưu tiên cao nhất mà điều kiện kích hoạt $C_i$ của nó thỏa mãn** (tức là $C_i = \text{True}$ và mọi $C_j = \text{False}$ với $j < i$); nếu không có điều kiện nào từ $C_0$ đến $C_{N-2}$ thỏa mãn, hệ thống thực thi hành vi mặc định $b_{N-1}$.
- *Ví dụ đối với phe Đi săn (Chaser):* $b_0 = \text{Bắn mục tiêu}$ ($C_0$: mục tiêu trong tầm bắn và súng đã hồi chiêu) $\succ b_1 = \text{Đuổi mục tiêu}$ ($C_1$: nhìn thấy mục tiêu trong tầm nhìn) $\succ b_2 = \text{Lùng sục quanh vị trí mất dấu}$ ($C_2$: vừa mất dấu mục tiêu và chưa hết thời gian tìm kiếm) $\succ b_3 = \text{Đi tuần ngẫu nhiên}$ (mặc định).
- *Ví dụ đối với phe Chạy trốn (Runner):* $b_0 = \text{Nấp sau vật cản}$ ($C_0$: có Chaser đe dọa gần và tìm được điểm khuất tầm nhìn) $\succ b_1 = \text{Chạy trốn trống trải kèm tung kỹ năng}$ ($C_1$: có Chaser đe dọa gần nhưng không có chỗ nấp) $\succ b_2 = \text{Đi dạo}$ (mặc định).

Bài toán đặt ra là lựa chọn một kiến trúc phần mềm biểu diễn quy tắc ưu tiên này sao cho vừa phản ứng tức thì khi các điều kiện $C_i$ biến đổi liên tục trong không gian 3D, vừa giữ cho cấu trúc mã nguồn gọn gàng, dễ mở rộng khi số lượng hành vi $N$ tăng lên.

#### 2.1.2. Khảo sát các kiến trúc ra quyết định phổ biến (FSM, HFSM, BT, Utility AI, GOAP)
Trong công nghiệp phát triển game, năm kiến trúc ra quyết định phổ biến nhất bao gồm [1], [2], [3], [7], [8]:

##### a) Máy trạng thái hữu hạn (FSM) và FSM phân cấp (HFSM)
- **FSM thuần túy (Flat FSM):** Biểu diễn mỗi hành vi $b_i$ thành một trạng thái độc lập $s_i$. Vì một trạng thái bất kỳ $s_{\text{from}}$ đều có khả năng phải nhường quyền cho một hành vi ưu tiên cao hơn hoặc rơi về một hành vi ưu tiên thấp hơn khi điều kiện thay đổi, người lập trình phải khai báo tường minh các cạnh chuyển tiếp có hướng $(s_{\text{from}}, \text{Condition}, s_{\text{to}})$.
- **FSM phân cấp (Hierarchical FSM – HFSM):** Gom các trạng thái có liên quan vào một siêu trạng thái (*Super-state*, ví dụ gom *Bắn* và *Đuổi* vào siêu trạng thái *Chiến đấu*) để dùng chung các đường chuyển tiếp thoát ra ngoài. HFSM giảm được một phần số cạnh chuyển tiếp nhưng lại làm luồng điều khiển bị phân mảnh qua nhiều tầng trạng thái lồng nhau, và việc tái sử dụng một trạng thái con sang siêu trạng thái khác vẫn rất hạn chế.

##### b) Cây hành vi (Behavior Tree – BT)
Thay vì lưu giữ nhân vật ở cố định một trạng thái rồi tìm đường nhảy sang trạng thái khác như đồ thị FSM, Behavior Tree [2] tổ chức quyết định thành một cây phân cấp gồm 4 loại nút cốt lõi (Hình 2.1):
- **Nút `Selector` (Fallback / Cổng OR ưu tiên):** Duyệt lần lượt các nhánh con từ trái sang phải. Ngay khi một nhánh con trả về `Success` hoặc `Running`, `Selector` lập tức dừng việc duyệt các nhánh còn lại (*short-circuit*) và trả kết quả đó lên nút cha. `Selector` chỉ trả về `Failure` khi tất cả các nhánh con đều thất bại.
- **Nút `Sequence` (Chuỗi tuần tự / Cổng AND):** Duyệt lần lượt các nhánh con từ trái sang phải. Ngay khi một nhánh con trả về `Failure` hoặc `Running`, `Sequence` lập tức dừng chuỗi và trả kết quả đó lên nút cha. `Sequence` chỉ trả về `Success` khi toàn bộ các nhánh con đều thành công.
- **Nút lá điều kiện (`ConditionNode`):** Kiểm tra một mệnh đề logic trên `Blackboard`, trả về `Success` nếu đúng và `Failure` nếu sai (không bao giờ trả về `Running`).
- **Nút lá hành động (`ActionNode`):** Thực thi một lệnh điều khiển lên thân xác nhân vật và trả về `Success`, `Failure` hoặc `Running`.

```mermaid
flowchart TB
    ROOT["Selector (?)<br/><i>Chọn nhánh ưu tiên đầu tiên khác Failure</i>"]
    SEQ1["Sequence (→)<br/><i>Thực thi tuần tự nếu điều kiện đúng</i>"]
    SEQ2["Sequence (→)"]
    ACT_DEF["ActionNode<br/>Hành vi mặc định b_(N-1)<br/>(Ví dụ: Wander)"]

    COND1["ConditionNode<br/>Kiểm tra điều kiện C_0<br/>(Ví dụ: CanShoot?)"]
    ACT1["ActionNode<br/>Thực thi hành động b_0<br/>(Ví dụ: AimAndShoot)"]

    COND2["ConditionNode<br/>Kiểm tra điều kiện C_1<br/>(Ví dụ: HasTarget?)"]
    ACT2["ActionNode<br/>Thực thi hành động b_1<br/>(Ví dụ: ChaseTarget)"]

    ROOT -->|"Ưu tiên 1"| SEQ1
    ROOT -->|"Ưu tiên 2"| SEQ2
    ROOT -->|"Ưu tiên cuối (Fallback)"| ACT_DEF

    SEQ1 -->|"Bước 1"| COND1
    SEQ1 -->|"Bước 2"| ACT1

    SEQ2 -->|"Bước 1"| COND2
    SEQ2 -->|"Bước 2"| ACT2

    style ROOT fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style SEQ1 fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style SEQ2 fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style ACT1 fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style ACT2 fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style ACT_DEF fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
```
*Hình 2.1. Cấu trúc 4 loại Node nền tảng trong Behavior Tree (`Selector`, `Sequence`, `ConditionNode`, `ActionNode`)*

##### c) Hệ thống dựa trên điểm hữu ích (Utility AI) và Lập kế hoạch hướng mục tiêu (GOAP)
- **Utility AI:** Mỗi hành vi tự tính một điểm số thực liên tục $U_i \in [0, 1]$ thông qua các hàm đường cong đánh giá (*response curves*) dựa trên nhiều biến số (máu, khoảng cách, đạn...), sau đó bộ não chọn hành vi có điểm cao nhất. Kiến trúc này phù hợp với game mô phỏng đời sống (như *The Sims*) hoặc chiến thuật phức tạp, nhưng gây khó khăn khi cần ép NPC tuân thủ tuyệt đối luật ưu tiên cứng (ví dụ: có mục tiêu trong tầm bắn thì bắt buộc phải bắn ngay) vì các đường cong điểm số rất dễ giao cắt nhau ngoài ý muốn.
- **GOAP (Goal-Oriented Action Planning):** Sử dụng thuật toán tìm kiếm $A^*$ trên không gian trạng thái logic (tiền điều kiện *Preconditions* và hệ quả *Effects* của từng hành động) để tự động ghép nối một chuỗi hành động dẫn tới mục tiêu. GOAP mạnh khi chuỗi hành động dài và nhiều bước trung gian (như *tìm rìu $\rightarrow$ chặt cây $\rightarrow$ lấy củi $\rightarrow$ nhóm lửa*), nhưng chi phí tìm kiếm kế hoạch rất đắt và dư thừa đối với game đuổi bắt nhịp độ nhanh vốn có tập hành vi phản xạ trực tiếp.

Bảng 2.1 tổng hợp bức tranh so sánh giữa 5 kiến trúc trên.

*Bảng 2.1. So sánh tổng quan 5 kiến trúc ra quyết định phổ biến trong Game AI*

| Kiến trúc | Nguyên lý cốt lõi | Độ phức tạp mở rộng | Tính kiểm soát của người thiết kế | Chi phí CPU mỗi nhịp | Mức độ phù hợp với Game đuổi bắt 4v4 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| **Flat FSM** | Đồ thị trạng thái và bảng chuyển tiếp phẳng | Cao — $\mathcal{O}(N^2)$ chuyển tiếp | Cao ở quy mô nhỏ, dễ rối khi $N \ge 4$ | Rất thấp | Chỉ phù hợp làm mô hình đối chứng hoặc NPC rất đơn giản |
| **HFSM** | Máy trạng thái lồng nhau theo tầng | Trung bình | Khá, nhưng chuyển tiếp liên tầng phức tạp | Rất thấp | Trung bình; kém linh hoạt hơn BT khi tái sử dụng nhánh |
| **Behavior Tree (BT)** | Cây phân cấp `Selector` / `Sequence` duyệt theo ưu tiên | **Thấp — Tuyến tính $\mathcal{O}(N)$** | **Rất cao (tường minh từ trái sang phải)** | **Rất thấp** | **Rất phù hợp (Kiến trúc chính của đề tài)** |
| **Utility AI** | Chấm điểm liên tục $U_i \in [0, 1]$ cho từng hành vi | Tuyến tính theo số đường cong | Trung bình (khó cân chỉnh trọng số đường cong) | Trung bình | Không cần thiết vì luật ưu tiên đuổi/bắn/trốn đã rõ ràng |
| **GOAP** | Tìm kiếm $A^*$ ghép chuỗi hành động theo Precondition/Effect | Cao theo không gian trạng thái | Thấp (AI tự ghép chuỗi khó đoán trước) | Cao | Không phù hợp với phản xạ đuổi bắt thời gian thực trên di động |

#### 2.1.3. So sánh định tính và định lượng chuyên sâu giữa Behavior Tree (BT) và Finite State Machine (FSM)
Để chứng minh một cách khoa học vì sao đề tài lựa chọn **Behavior Tree** thay vì **Finite State Machine**, cần đặt hai kiến trúc này lên bàn cân đối chiếu trên cả hai phương diện: **các tiêu chí định tính** (về mặt kỹ thuật phần mềm) và **các chỉ số định lượng** (về mặt toán học và số đo thực nghiệm).

##### a) Phân tích và đối chiếu theo các tiêu chí Định tính (Qualitative Comparison)
1. **Sự tách biệt giữa Hành vi và Quy tắc chuyển đổi (Decoupling vs. Tight Coupling):**
   - Trong **FSM**, để một trạng thái $s_i$ hoạt động đúng trong hệ thống, bảng chuyển tiếp đi ra từ $s_i$ phải "biết" sự tồn tại của mọi trạng thái khác $s_j$ cùng điều kiện kích hoạt của chúng. Khi thêm một hành vi mới (ví dụ thêm hành vi *Lùng sục – Search* xen vào giữa *Đuổi* và *Đi tuần*), người lập trình buộc phải sửa đổi các chuyển tiếp đi ra từ *Bắn*, từ *Đuổi*, và viết mới các chuyển tiếp từ *Lùng sục* đi tới *Bắn*, *Đuổi*, *Đi tuần*.
   - Trong **Behavior Tree**, mỗi nhánh hành vi (một cụm `Sequence(ConditionNode, ActionNode)`) hoàn toàn không biết đến sự tồn tại của các nhánh anh em đứng trước hay đứng sau nó. Trách nhiệm quyết định thứ tự ưu tiên thuộc về nút cha `Selector`. Do đó, việc thêm hành vi *Lùng sục* chỉ đơn giản là chèn thêm 1 nút vào danh sách con của `Selector`.
2. **Nơi lưu trữ bộ nhớ trạng thái qua nhiều nhịp (State Memory Encapsulation):**
   - Đây là một điểm đánh đổi định tính rất đáng chú ý: Trong **FSM**, vì đối tượng trạng thái hiện hành (`CurrentState`) được giữ sống liên tục cho đến khi có chuyển tiếp xảy ra, các biến nhớ tạm thời của hành vi (như danh sách 4 điểm quét `points`, chỉ số điểm đang đi tới `index`, thời điểm bắt đầu tìm kiếm `startedAt` trong `SearchState`, hay tọa độ điểm nấp `point` trong `HideState`) có thể được khai báo làm các trường `private` đóng gói kín ngay bên trong lớp trạng thái đó, không làm ảnh hưởng tới `Blackboard` chung.
   - Ngược lại, trong **Behavior Tree** (theo cơ chế duyệt lại từ gốc mỗi nhịp), bản thân các nút trên cây là phi trạng thái (*Stateless*) — cây không lưu giữ việc nhịp trước nó đã dừng ở nút nào. Vì vậy, mọi trạng thái cần ghi nhớ qua nhiều nhịp tick (như `ChaserHadTarget`, `SearchStartedAt`, `SearchPoints`, `SearchIndex` hay `CoverPoint`) bắt buộc phải được khai báo tường minh trên đối tượng ngữ cảnh `Blackboard`.
3. **Tính trực quan của thứ tự ưu tiên (Priority Transparency):**
   - Với **BT**, thứ tự ưu tiên của NPC trùng khớp tuyệt đối với thứ tự đọc văn bản từ trên xuống dưới trong hàm `BuildTree()`.
   - Với **FSM**, thứ tự ưu tiên bị ẩn bên trong thứ tự sắp xếp các dòng của bảng chuyển tiếp `List<FsmTransition>` hoặc phải viết lặp lại các mệnh đề phủ định của trạng thái ưu tiên cao hơn (ví dụ: điều kiện chuyển sang `Chase` phải viết là `HasTarget && !CanShoot`).

Bảng 2.2 tổng hợp 6 tiêu chí so sánh định tính giữa hai kiến trúc.

*Bảng 2.2. Bảng so sánh theo nhóm tiêu chí Định tính giữa Behavior Tree (BT) và Finite State Machine (FSM)*

| Tiêu chí định tính | Finite State Machine (FSM) | Behavior Tree (BT) | Đánh giá ưu thế |
| :--- | :--- | :--- | :--- |
| **1. Mô hình cấu trúc** | Đồ thị có hướng phẳng (*Directed Graph*) gồm các đỉnh trạng thái và các cung chuyển tiếp | Cây phân cấp có gốc (*Rooted Tree*) gồm nút điều hướng (`Selector`, `Sequence`) và nút lá | **BT ưu thế:** Cấu trúc phân cấp loại bỏ hoàn toàn các dây chuyển tiếp chéo chằng chịt. |
| **2. Tính mô-đun khi mở rộng (Modularity)** | **Liên kết chặt:** Thêm/xóa 1 trạng thái đòi hỏi phải rà soát và nối lại các cung chuyển tiếp từ mọi trạng thái cũ liên quan | **Liên kết lỏng:** Mỗi nhánh con độc lập; thêm/xóa hành vi chỉ là chèn hoặc gỡ 1 phần tử trong mảng con của `Selector` | **BT vượt trội:** Tuân thủ nguyên lý Đóng/Mở (*Open-Closed Principle*), giảm rủi ro sinh lỗi hồi quy. |
| **3. Biểu diễn thứ tự ưu tiên** | Phân tán trong các điều kiện phủ định (`HasTarget && !CanShoot`) hoặc phụ thuộc ngầm vào thứ tự dòng trong bảng chuyển tiếp | Tập trung và tường minh: nhánh đứng trước trong `Selector` tự động có quyền ưu tiên cao hơn nhánh đứng sau | **BT ưu thế:** Dễ đọc, dễ kiểm chứng tính đúng đắn của luật ưu tiên. |
| **4. Đóng gói bộ nhớ trạng thái (State Memory)** | **Đóng gói cục bộ tốt:** Trạng thái tự giữ biến riêng (`private fields` trong `SearchState`, `HideState`) và có vòng đời `Enter`/`Exit` rõ ràng | **Phải đặt trên `Blackboard`:** Vì cây duyệt lại từ `Root` mỗi nhịp, các nút không giữ trạng thái mà phải đọc/ghi biến nhớ trên `Blackboard` | **FSM ưu thế** về đóng gói biến nhớ cục bộ; BT đánh đổi một vài trường trên `Blackboard` để giữ các Node thuần khiết. |
| **5. Khả năng tái sử dụng (Reusability)** | Thấp: Các lớp trạng thái và bảng chuyển tiếp gắn chặt với tập trạng thái của riêng loại NPC đó | Cao: Các `ConditionNode` và `ActionNode` chỉ bọc các hàm tĩnh `Func<Blackboard, ...>`, dễ dàng tổ hợp lại thành cây mới | **BT ưu thế:** Tách biệt hoàn toàn logic hành động và cấu trúc cây. |
| **6. Khả năng gỡ lỗi & giải thích (Debugging)** | Dễ theo dõi khi $N \le 3$, nhưng khó phát hiện lỗi thiếu cạnh chuyển tiếp hoặc chu trình chuyển tiếp quẩn khi $N$ lớn | Mô hình hộp trắng (*White-box*): Luồng đánh giá luôn đi một chiều từ `Root` xuống lá, không bao giờ bị kẹt trong trạng thái mồ côi | **BT ưu thế** trong kiểm thử và bảo trì dài hạn. |

##### b) Phân tích và thiết lập hệ thống chỉ số Định lượng (Quantitative Comparison)
Về mặt toán học, xét bài toán gồm $N$ hành vi có thứ tự ưu tiên từ $b_0$ đến $b_{N-1}$ (trong đó $b_{N-1}$ là hành vi mặc định không cần điều kiện kích hoạt):
- **Đối với Behavior Tree:** Cây được cấu thành từ 1 nút gốc `Selector`, bên trong chứa $N - 1$ nhánh `Sequence` (mỗi nhánh `Sequence` gồm đúng 1 `ConditionNode` kiểm tra $C_i$ và 1 `ActionNode` thực thi $b_i$, tổng cộng 3 nút cho mỗi nhánh có điều kiện), cộng thêm 1 `ActionNode` cuối cùng cho hành vi mặc định $b_{N-1}$. Do đó, tổng số nút của cây tăng trưởng **tuyến tính bậc nhất $\mathcal{O}(N)$** theo công thức chính xác:
  $$\text{Nodes}_{\text{BT}}(N) = 1 + 3(N - 1) + 1 = 3N - 1$$
- **Đối với Finite State Machine thuần túy (Pure / Order-leaning FSM):** Máy trạng thái có $N$ đỉnh trạng thái. Vì tại bất kỳ nhịp nào, từ một trạng thái hiện hành $s_{\text{from}}$ bất kỳ, nếu điều kiện môi trường thay đổi, NPC đều có thể phải chuyển trực tiếp sang bất kỳ một trong $N - 1$ trạng thái còn lại $s_{\text{to}} \ne s_{\text{from}}$ (một đồ thị có hướng đầy đủ $K_N$), nên tổng số cung chuyển tiếp trong bảng tăng trưởng theo **hàm bậc hai $\mathcal{O}(N^2)$**:
  $$\text{Transitions}_{\text{FSM}}(N) = N(N - 1) = N^2 - N$$
  *(Lưu ý: Nếu cho phép dùng chuyển tiếp "từ bất kỳ trạng thái nào" – `Any-State Transition` với `From = null`, số dòng chuyển tiếp của FSM có thể rút xuống còn $N$ dòng, nhưng khi đó FSM thực chất đã thoái hóa thành một danh sách quét ưu tiên phẳng giống hệt một nút `Selector` đơn cấp của BT và đánh mất ý nghĩa đồ thị chuyển tiếp trạng thái riêng biệt).*

Hình 2.2 minh họa trực quan sự khác biệt định lượng này ngay trên bài toán mở rộng của dự án: khi bổ sung hành vi thứ 4 là **Lùng sục (`Search`)** vào bộ não của NPC Đi săn (`Chaser`), cây hành vi `ChaserAIBrain` chỉ cần chèn thêm **+1 nút** (`ActionNode(SearchBranch)`), nâng tổng số nút từ $8 \to 9$; trong khi máy trạng thái `ChaserFsmBrain` phải nối thêm **+5 cung chuyển tiếp mới** (từ `Shoot` sang `Search`, từ `Chase` sang `Search`, và từ `Search` thoát ra `Shoot`, `Chase`, `Wander`), làm bảng chuyển tiếp phình to từ $6 \to 11$ dòng.

```mermaid
flowchart TB
    subgraph BT_CMP["1. Behavior Tree (ChaserAIBrain): Mở rộng từ 8 → 9 Nodes (Chỉ chèn +1 Node)"]
        direction TB
        B_ROOT["Selector (Root)"]
        B_SEQ1["Sequence: Bắn"] --> B_C1["CanShoot"] & B_A1["AimAndShoot"]
        B_SEQ2["Sequence: Đuổi"] --> B_C2["HasTarget"] & B_A2["ChaseTarget"]
        B_SEARCH["ActionNode: SearchBranch<br/><b>(+1 Node duy nhất được thêm vào)</b>"]
        B_WANDER["ActionNode: Wander"]

        B_ROOT -->|"1"| B_SEQ1
        B_ROOT -->|"2"| B_SEQ2
        B_ROOT ==>|"3 (Chèn mới)"| B_SEARCH
        B_ROOT -->|"4"| B_WANDER
    end

    subgraph FSM_CMP["2. Finite State Machine (ChaserFsmBrain): Mở rộng từ 6 → 11 Chuyển tiếp (Phải nối +5 Cạnh mới)"]
        direction LR
        F_SHOOT(("Shoot"))
        F_CHASE(("Chase"))
        F_SEARCH(("SearchState<br/><b>(Đỉnh mới)</b>"))
        F_WANDER(("Wander"))

        F_SHOOT <-->|"2 cạnh cũ"| F_CHASE
        F_SHOOT <-->|"2 cạnh cũ"| F_WANDER
        F_CHASE <-->|"2 cạnh cũ"| F_WANDER

        F_SHOOT ==>|"CanStartSearch (+1)"| F_SEARCH
        F_CHASE ==>|"CanStartSearch (+2)"| F_SEARCH
        F_SEARCH ==>|"CanShoot (+3)"| F_SHOOT
        F_SEARCH ==>|"ChaseNotShoot (+4)"| F_CHASE
        F_SEARCH ==>|"search.IsOver (+5)"| F_WANDER
    end

    style B_SEARCH fill:#ffcc80,stroke:#e65100,stroke-width:3px,color:#000
    style F_SEARCH fill:#ffcc80,stroke:#e65100,stroke-width:3px,color:#000
```
*Hình 2.2. Sơ đồ trực quan đối chiếu cấu trúc mở rộng khi thêm hành vi `Search` cho Chaser: Behavior Tree chỉ tăng +1 Node (`8 → 9`) so với FSM phải nối thêm +5 cạnh chuyển tiếp (`6 → 11`)*

Bảng 2.3 hệ thống hóa 6 nhóm chỉ số định lượng được đề tài sử dụng để đo đạc và kiểm chứng thực nghiệm giữa BT và FSM (kết quả số đo chi tiết được trình bày tại Phần 4, Mục 4.3).

*Bảng 2.3. Bảng hệ thống hóa nhóm chỉ số Định lượng dùng để đo đạc và đối chiếu giữa Behavior Tree (BT) và Finite State Machine (FSM)*

| STT | Nhóm chỉ số định lượng | Ký hiệu & Đơn vị đo | Phương pháp đo đạc trong dự án | Mục đích kiểm chứng |
| :-: | :--- | :--- | :--- | :--- |
| **1** | **Độ phức tạp cấu trúc theo quy mô $N$ hành vi** | $\text{Nodes}(N)$ vs. $\text{Trans}(N)$ *(Số phần tử)* | Sinh tự động mô hình `PriorityModel` với $N = 2\dots 10$ hành vi ưu tiên, đếm số Node của BT và số dòng `FsmTransition` của FSM | Chứng minh quy luật tuyến tính $3N - 1$ của BT so với quy luật bậc hai $N(N - 1)$ của FSM. |
| **2** | **Chi phí mở rộng một hành vi mới (*Extension Cost*)** | $\Delta\text{Nodes}$, $\Delta\text{Trans}$, $\Delta\text{LOC}$ *(Dòng code thêm mới)* | Thực hiện 4 commit độc lập khi thêm hành vi `Search` (Chaser) và `Hide` (Runner), đo bằng `git diff --stat` và bộ đếm `LOC` chuẩn hóa | Đo chính xác công sức lập trình và mức độ phình to cấu trúc khi nâng cấp AI trong thực tế. |
| **3** | **Dung lượng mã nguồn tĩnh (*Static Code Metrics*)** | `LOC` *(Lines of Code — bỏ dòng trống & comment)* | Quét tự động toàn bộ các tệp lớp bộ não (`ChaserAIBrain`, `ChaserFsmBrain`, `RunnerAIBrain`, `RunnerFsmBrain`) xuất ra `static-metrics.csv` | So sánh độ ngắn gọn, súc tích của tầng ra quyết định giữa hai kiến trúc. |
| **4** | **Chi phí CPU riêng phần chọn nhánh (*Selection Cost*)** | `ns/tick` *(Nanoseconds trên mỗi lần quyết định)* | Viết benchmark EditMode chạy hàng trăm nghìn lượt `Tick()` trên mọi tổ hợp cờ điều kiện $\{0, 1\}^{N-1}$ với hành động rỗng (không gọi `NavMesh`) | Đo tốc độ duyệt cấu trúc thuần túy của cây BT so với việc quét bảng chuyển tiếp phẳng của `StateMachine.Tick`. |
| **5** | **Thời gian quyết định thực tế trong trận (*In-Match Decide Time*)** | `decide_ms` *(Milliseconds / tick)* | Đặt đồng hồ đo độ phân giải cao `Stopwatch` bao quanh hàm `Decide(Blackboard)` trong `AIBrain.Update()`, ghi nhận trung bình và cực đại qua 240 trận | Kiểm chứng cả hai kiến trúc ở tần số $8\text{ Hz}$ có đáp ứng ngân sách thời gian thực trên thiết bị di động hay không. |
| **6** | **Chỉ số kết quả lối chơi & tần suất chuyển hành vi (*Gameplay & Switching Metrics*)** | Tỉ lệ thắng (`%`, Wilson 95% CI), Thời gian bắt (`s`), Số lần đổi hành vi (`switches/min`) | Chạy tự động 240 trận đấu 8 AI ở tốc độ $3\times$ qua 4 cặp đấu chéo (`bt_bt`, `fsm_fsm`, `bt_fsm`, `fsm_bt`), kiểm định bằng *Fisher's exact test* | Chứng minh hai kiến trúc đạt chất lượng lối chơi tương đương nhau và các hành vi mở rộng thực sự phát huy tác dụng. |

---

### 2.2. Phân loại các biến thể kỹ thuật của Behavior Tree và lựa chọn cơ chế thực thi

#### 2.2.1. Bốn tiêu chí cốt lõi phân loại các biến thể kỹ thuật Behavior Tree
Trong phát triển game hiện đại, Behavior Tree không chỉ có một khuôn mẫu cài đặt duy nhất mà được chia thành nhiều biến thể kỹ thuật khác nhau tùy thuộc vào quy mô số lượng NPC, đặc thù thể loại game và giới hạn phần cứng. Dựa trên tài liệu tổng quan về kiến trúc BT trong Unity C# [2], [5], [6], [7], [8], các biến thể kỹ thuật của Behavior Tree được phân loại dựa trên **4 tiêu chí cốt lõi**:
1. **Theo cơ chế thực thi (*Execution Model*):** Quy định cách thức và thời điểm cây duyệt các nút (`Tick-based / Polling BT` so với `Event-Driven BT`), ảnh hưởng trực tiếp đến chi phí CPU và độ trễ phản hồi của NPC.
2. **Theo logic ra quyết định (*Decision Logic*):** Quy định cách nút điều hướng cha lựa chọn nhánh con để chạy (`Priority / Deterministic BT`, `Stochastic / Weighted Random BT`, hay `Utility-based BT`), quyết định tính quy luật hay tính ngẫu nhiên của NPC.
3. **Theo kiến trúc dữ liệu và bộ nhớ (*Memory & Data Architecture*):** Quy định cách cấp phát cây và lưu trữ trạng thái thực thi trong bộ nhớ RAM (`Instanced BT`, `Shared / Stateless BT`, hay `Data-Oriented BT`), đặc biệt quan trọng trong môi trường có bộ thu gom rác (*Garbage Collector – GC*) như Unity C#.
4. **Theo cấu trúc đồ thị và mức độ lai ghép (*Topology & Hybridization*):** Quy định hình thái liên kết giữa các nhánh hoặc sự kết hợp với các kiến trúc khác (`Pure Behavior Tree`, `Behavior Graph`, hay `Hybrid FSM + BT`).

Bảng 2.4 tóm tắt bức tranh phân loại 4 tiêu chí này trước khi đi sâu vào phân tích từng tiêu chí.

*Bảng 2.4. Phân loại các biến thể kỹ thuật Behavior Tree theo 4 tiêu chí cốt lõi*

| Tiêu chí phân loại | Các biến thể kỹ thuật chính | Đặc điểm nhận diện cốt lõi | Trường hợp áp dụng điển hình |
| :--- | :--- | :--- | :--- |
| **1. Cơ chế thực thi**<br>*(Execution Model)* | - **Tick-based / Polling BT**<br>- **Event-Driven BT** | - Duyệt lại từ gốc (`Root`) theo chu kỳ cố định.<br>- Giữ tại nút `Running`, chỉ đánh giá lại khi có sự kiện + `Observer Abort`. | - Cây quy mô vừa/nhỏ, dữ liệu không gian biến thiên liên tục.<br>- Cây rất sâu/lớn (hàng trăm nút), điều kiện ít thay đổi. |
| **2. Logic ra quyết định**<br>*(Decision Logic)* | - **Priority / Deterministic BT**<br>- **Stochastic / Weighted Random BT**<br>- **Utility-based BT** | - Duyệt cứng từ trái sang phải theo `Selector` / `Sequence`.<br>- Chọn nhánh con theo trọng số xác suất ngẫu nhiên.<br>- Chấm điểm hữu ích cho từng nhánh rồi chọn nhánh điểm cao nhất. | - NPC hành động theo chiến thuật rõ ràng, dễ kiểm soát và gỡ lỗi.<br>- Quái vật / Boss cần đòn đánh biến hóa khó đoán.<br>- Game nhập vai (RPG), sinh tồn hoặc chiến thuật nhiều biến số. |
| **3. Kiến trúc bộ nhớ**<br>*(Architecture)* | - **Instanced BT**<br>- **Shared / Stateless BT**<br>- **Data-Oriented BT** | - Mỗi NPC khởi tạo một bản sao cây riêng trong RAM.<br>- Nhiều NPC dùng chung cây, tách toàn bộ trạng thái ra `Blackboard`/Context.<br>- Trải phẳng cây thành mảng `struct/array` chạy đa luồng (Jobs/Burst). | - Số lượng NPC ít (dưới vài chục cá thể), cần code nhanh và rõ ràng.<br>- Hàng trăm NPC cùng loại lặp lại hành vi.<br>- Hàng nghìn đơn vị cùng lúc (RTS, Horde Survival). |
| **4. Cấu trúc & Lai ghép**<br>*(Topology & Hybrid)* | - **Pure Behavior Tree**<br>- **Behavior Graph**<br>- **Hybrid FSM + BT** | - Cây phân cấp thuần túy, mỗi nút con có đúng một nút cha.<br>- Cho phép các nhánh gộp lại (*merge*) thành đồ thị DAG.<br>- Dùng FSM ở tầng cao chia trạng thái lớn, mỗi trạng thái chạy một BT nhỏ. | - Hệ thống hành vi NPC tiêu chuẩn, cấu trúc rõ ràng.<br>- Luồng tương tác hội thoại hoặc chuỗi nhiệm vụ phức tạp.<br>- NPC thế giới mở có nhiều chế độ sống hoàn toàn tách biệt. |

#### 2.2.2. Phân loại theo cơ chế thực thi (Execution Model): So sánh định tính và định lượng giữa Tick-based / Polling BT với Event-Driven BT
Trong bốn tiêu chí trên, **Cơ chế thực thi (*Execution Model*)** là quyết định kỹ thuật quan trọng nhất vì nó định hình toàn bộ vòng lặp của lớp cơ sở `AIBrain` và cách viết từng nút trong gói `BehaviourTree`. Mục này phân tích nguyên lý của hai trường phái — **Tick-based / Polling BT** và **Event-Driven BT** — rồi so sánh trực tiếp chúng bằng các tiêu chí định tính, chỉ số định lượng và sơ đồ luồng thực thi.

##### a) Kỹ thuật Tick-based / Polling BT (Duyệt tuần hoàn) và cải tiến Throttled Polling
- **Nguyên lý hoạt động:** Ở mỗi nhịp thực thi (*tick* — có thể là mỗi khung hình hoặc mỗi chu kỳ thời gian định sẵn $\Delta t$ như $0,125$ giây), hệ thống luôn bắt đầu duyệt lại từ nút gốc (`Root.Tick(Blackboard)`) đi xuống các nhánh con theo thứ tự ưu tiên từ trái sang phải. Tại các nút điều hướng `Selector` và `Sequence`, cơ chế ngắt mạch (*short-circuit evaluation*) đảm bảo cây chỉ đi sâu vào nhánh khả thi đầu tiên và bỏ qua ngay các nhánh bên phải.
- **Ưu điểm:**
  - *Độ phản hồi tức thì và tự nhiên với dữ liệu liên tục:* Trong game đuổi bắt 3D, vị trí của 8 nhân vật thay đổi ở từng khung hình, kéo theo khoảng cách Euclid và đường nhìn thẳng (`Line-of-Sight`) biến thiên liên tục. Việc duyệt lại từ gốc sau mỗi lần quét cảm biến `Sensor.Sense(Blackboard)` đảm bảo rằng ngay khi một điều kiện ưu tiên cao hơn thỏa mãn (ví dụ: mục tiêu vừa bước vào tầm bắn $6\text{m}$ hoặc một Chaser vừa xuất hiện trong bán kính đe dọa $9\text{m}$), nhánh ưu tiên cao hơn ở bên trái sẽ tự động chiếm quyền điều khiển ngay ở nhịp tick đó mà không cần viết thêm bất kỳ cơ chế thông báo ngắt (*abort*) nào.
  - *Kiến trúc nút phi trạng thái (Stateless Nodes) cực kỳ đơn giản:* Vì cây luôn đánh giá lại từ gốc, các nút `Selector`, `Sequence`, `ConditionNode`, `ActionNode` không cần lưu con trỏ "đang dừng ở nhánh con thứ mấy", không cần quản lý ngăn xếp thực thi (*execution call stack*) và không cần hàm hủy ngang xương (`OnAbort`). Toàn bộ lõi BT có thể được cài đặt thuần C# trong chưa đầy 100 dòng mã nguồn, cực kỳ dễ đọc và kiểm thử đơn vị.
- **Hạn chế của Polling mỗi khung hình và Giải pháp khắc phục bằng Throttled & Desynchronized Polling:**
  - Nếu gọi `Root.Tick()` ở mọi khung hình vật lý ($60 - 120\text{ Hz}$) trên một cây rất lớn, CPU sẽ lãng phí tài nguyên để kiểm tra lặp đi lặp lại các điều kiện chưa thay đổi.
  - Tuy nhiên, hạn chế này được khắc phục triệt để bằng kỹ thuật **Điều tiết nhịp (*Throttled Tick*) kết hợp Lệch pha ngẫu nhiên (*Phase Desynchronization*)**: Thay vì duyệt cây ở tần số khung hình $60 - 120\text{ Hz}$, bộ não AI chỉ kích hoạt chu trình `Sensor.Sense()` $\rightarrow$ `Root.Tick()` ở một tần số cố định thấp hơn là `TickRateHz` (trong dự án là $8\text{ Hz}$, tức $\Delta t = 1 / 8 = 0,125\text{s}$), trong khi `NavMeshAgent` và `CharacterController` vẫn di chuyển nhân vật mượt mà ở từng khung hình. Đồng thời, bộ đếm thời gian `accum` của mỗi NPC được khởi tạo ngẫu nhiên trong khoảng $[0, \Delta t]$ để 7–8 NPC không bao giờ duyệt cây vào cùng một khung hình.

##### b) Kỹ thuật Event-Driven BT (Hướng sự kiện kèm Observer Abort)
- **Nguyên lý hoạt động:** Khi một nút hành động trả về trạng thái `Running`, cây hành vi **giữ nguyên con trỏ thực thi** tại nút đó ở các nhịp tiếp theo mà không duyệt lại từ nút gốc `Root`. Để NPC vẫn có thể phản ứng khi tình huống thay đổi (chẳng hạn đang đi tuần thì bị tấn công hoặc nhìn thấy mục tiêu), kỹ thuật này bắt buộc phải đi kèm cơ chế **Observer Abort** (còn gọi là *Conditional Aborts* trong Behavior Designer hay Unreal Engine BT): các nút điều kiện ở nhánh ưu tiên cao hơn phải đăng ký làm "người quan sát" (*observer*) lắng nghe sự kiện thay đổi dữ liệu trên `Blackboard` (`OnBlackboardValueChanged`). Khi dữ liệu liên quan thay đổi và thỏa mãn điều kiện, bộ giám sát sẽ phát tín hiệu ngắt cưỡng bức (*Abort*) nhánh thấp hơn đang `Running`, gọi hàm dọn dẹp `OnAbort()` của nhánh cũ rồi chuyển con trỏ thực thi sang nhánh ưu tiên cao hơn.
- **Ưu điểm:** Tiết kiệm chi phí duyệt lại các nút điều kiện phía trên đối với những cây hành vi đồ sộ (hàng trăm đến hàng nghìn nút) mà trong đó các điều kiện hầu như giữ nguyên trong thời gian dài (ví dụ: trạng thái ngày/đêm, lượng máu khi không giao chiến, trạng thái nhiệm vụ trong game RPG thế giới mở).
- **Hạn chế đối với bài toán đuổi bắt 3D quy mô vừa:**
  - *Nghịch lý với dữ liệu không gian biến thiên liên tục:* Trong game đuổi bắt, các điều kiện cốt lõi như `CanShoot` (khoảng cách $\le 6\text{m}$), `HasTarget` (khoảng cách $\le 12\text{m}$ và không khuất tường) hay `ThreatNear` (khoảng cách $\le 9\text{m}$) đều phụ thuộc vào tọa độ 3D đang di chuyển liên tục của 8 nhân vật. Để `Blackboard` biết khi nào cần bắn sự kiện `OnTargetEnteredShootRange`, hệ thống cảm biến bên dưới **vẫn phải chạy vòng lặp Polling định kỳ** để tính khoảng cách và bắn `Raycast`. Như vậy, Event-Driven BT không hề loại bỏ được việc kiểm tra định kỳ mà chỉ chuyển chỗ việc kiểm tra đó từ cây sang tầng sự kiện `Blackboard`.
  - *Độ phức tạp mã nguồn và chi phí bộ nhớ:* Mỗi nút phải duy trì trạng thái vòng đời (`OnInitialize`, `OnUpdate`, `OnTerminate`, `OnAbort`), bộ điều phối cây phải duy trì danh sách các nút đang mở (*active node stack*) và bảng ánh xạ sự kiện (*event listeners*), làm tăng dung lượng bộ nhớ và rủi ro lỗi đồng bộ khi nhiều sự kiện ngắt xảy ra chồng lấp.

##### c) Sơ đồ trực quan và Bảng đối chiếu Định tính – Định lượng giữa hai kỹ thuật
Hình 2.3 minh họa trực quan sự khác biệt về luồng thực thi giữa hai kỹ thuật, và Bảng 2.5 tổng hợp đối chiếu chi tiết theo 7 tiêu chí định tính và định lượng.

```mermaid
flowchart TB
    subgraph TICK_MODEL["1. Kỹ thuật Tick-based / Polling BT (Đề tài sử dụng: Throttled 8 Hz + Lệch pha)"]
        direction LR
        TM_CLK["Bộ đếm chu kỳ<br/>Δt = 1 / TickRateHz = 0,125s<br/>(accum = Random(0, Δt))"]
        TM_SENSE["Sensor.Sense(bb)<br/>Quét vị trí & Raycast LOS"]
        TM_ROOT["Root.Tick(bb)<br/>Duyệt lại từ gốc xuống lá"]
        TM_SHORT["Short-circuit tại nhánh<br/>ưu tiên thỏa mãn đầu tiên"]
        TM_BODY["Thực thi ActionNode<br/>(MoveTo / UseAbility)"]

        TM_CLK -->|"Khi accum ≥ 0,125s"| TM_SENSE
        TM_SENSE -->|"Ghi trực tiếp vào<br/>trường Blackboard"| TM_ROOT
        TM_ROOT -->|"Selector / Sequence"| TM_SHORT
        TM_SHORT -->|"Tự động chuyển hành vi<br/>không cần Abort"| TM_BODY
    end

    subgraph EVENT_MODEL["2. Kỹ thuật Event-Driven BT (Hướng sự kiện kèm Observer Abort)"]
        direction LR
        EM_STACK["Bộ điều phối giữ con trỏ<br/>cố định tại Node đang Running<br/>(Bỏ qua duyệt từ Root)"]
        EM_BB["Blackboard có gắn<br/>Event Dispatcher"]
        EM_OBS["Bộ giám sát điều kiện<br/>Observer Abort (LowerPriority / Self)"]
        EM_ABORT["Gọi OnAbort() hủy nhánh cũ<br/>& nhảy con trỏ sang nhánh mới"]

        EM_BB -->|"Phát sự kiện<br/>OnValueChanged"| EM_OBS
        EM_OBS -->|"Nếu điều kiện ưu tiên<br/>cao hơn vừa thỏa mãn"| EM_ABORT
        EM_ABORT -->|"Cập nhật lại<br/>Active Stack"| EM_STACK
    end

    style TM_ROOT fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style TM_CLK fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style EM_OBS fill:#ffe0b2,stroke:#ef6c00,stroke-width:2px,color:#000
```
*Hình 2.3. Sơ đồ luồng thực thi đối chiếu trực tiếp giữa kỹ thuật Tick-based / Polling BT (Throttled 8 Hz) và kỹ thuật Event-Driven BT (Observer Abort)*

*Bảng 2.5. Bảng so sánh Định tính và Định lượng giữa kỹ thuật Tick-based / Polling BT (Mỗi frame vs. Throttled 8 Hz) và Event-Driven BT (Observer Abort)*

| Tiêu chí so sánh | Loại chỉ số | Tick-based / Polling BT mỗi Frame (Chuẩn 60–120 Hz) | **Throttled Tick-based / Polling BT (8 Hz — Đề tài lựa chọn)** | Event-Driven BT (kèm Observer Abort) |
| :--- | :---: | :--- | :--- | :--- |
| **1. Cơ chế duyệt cây & Chuyển nhánh ưu tiên** | Định tính | Duyệt lại từ `Root` ở mọi frame; nhánh ưu tiên cao hơn tự động thắng nhờ thứ tự `Selector`. | Duyệt lại từ `Root` mỗi chu kỳ $\Delta t = 0,125\text{s}$; nhánh ưu tiên cao hơn tự động thắng mà không cần cơ chế ngắt. | Giữ con trỏ tại nút `Running`; chuyển nhánh nhờ đăng ký sự kiện `Blackboard` và kích hoạt `Observer Abort`. |
| **2. Sự tương thích với dữ liệu không gian 3D biến thiên liên tục** | Định tính | Tương thích trực tiếp nhưng dư thừa tần suất kiểm tra. | **Tương thích tối ưu:** Tần số lấy mẫu không gian $8\text{ Hz}$ khớp tự nhiên với chu kỳ quét `Sensor.Sense()`. | **Kém tự nhiên:** Tọa độ 3D đổi liên tục mỗi frame nên tầng cảm biến vẫn phải polling ngầm để phát sự kiện giả lập. |
| **3. Độ phức tạp mã nguồn & Quản lý trạng thái Node** | Định tính | Đơn giản, các Node hoàn toàn phi trạng thái (*Stateless*). | **Rất đơn giản, minh bạch (Hộp trắng):** Lõi BT chỉ gồm 5 lớp thuần C# (~100 dòng code), không cần `OnAbort` hay `Call Stack`. | **Phức tạp cao:** Phải quản lý `Active Stack`, vòng đời `OnEnter`/`OnAbort`, đăng ký/hủy callback sự kiện trên `Blackboard`. |
| **4. Tần suất duyệt cây trên mỗi NPC** | Định lượng | $60 - 120\text{ lần/giây}$ | **$8\text{ lần/giây}$** (Giảm **$86,7\% - 93,3\%$** số lần duyệt so với Polling mỗi frame). | Biến thiên theo tần suất sự kiện ($0 - 20\text{ lần/giây}$). |
| **5. Độ trễ phản xạ tối đa (*Max Reaction Latency*)** | Định lượng | $8,3 - 16,7\text{ ms}$ (1 frame) | **$125\text{ ms}$ ($0,125\text{s}$)** — Nhanh gấp đôi phản xạ thị giác tự nhiên của người chơi ($\approx 250\text{ ms}$). | Phụ thuộc tần số quét của bộ phát sự kiện cảm biến bên dưới (thường cũng từ $100 - 200\text{ ms}$). |
| **6. Chi phí CPU cho 1 lần duyệt cây 9 Nodes (*Tree Traversal Cost*)** | Định lượng | $\approx 60 - 78\text{ ns/tick}$ (duyệt cây thuần túy) | **$\approx 60 - 78\text{ ns/tick}$** (duyệt cây) và **$< 0,035\text{ ms/tick}$** (gồm cả `Actions` & `NavMesh`). Tổng 7–8 NPC chỉ tốn **$\approx 1,1 - 1,4\text{ ms/giây}$**. | Tiết kiệm được vài chục nanosecond duyệt node nhưng tốn chi phí tra bảng callback `Dictionary` và cấp phát sự kiện. |
| **7. Khả năng chống tụt FPS đồng loạt (*Anti-Spike*)** | Định lượng | Kém: cả 8 NPC cùng chạy `Raycast` và duyệt cây ở mọi frame. | **Rất tốt:** Lệch pha ngẫu nhiên `accum = Random.Range(0, 0.125f)` phân tán 8 NPC sang các frame khác nhau. | Trung bình: Một sự kiện toàn cục có thể kích hoạt `Observer Abort` đồng loạt trên nhiều NPC trong cùng 1 frame. |

#### 2.2.3. Phân loại theo logic ra quyết định (Decision Logic)
Xét theo cách nút điều hướng cha lựa chọn nhánh con, đề tài đối chiếu ba biến thể:
1. **Priority / Deterministic BT (Ưu tiên cố định / Tất định):** Sử dụng `Selector` và `Sequence` duyệt tuần tự từ trái sang phải theo thứ tự ưu tiên cố định do người thiết kế quy định. Với cùng một trạng thái dữ liệu trên `Blackboard`, cây luôn đưa ra cùng một quyết định duy nhất. Biến thể này giúp hành vi của NPC rõ ràng, dễ kiểm chứng bằng Unit Test và đặc biệt phù hợp với luật chiến thuật của *ChaseGame* (nơi thứ tự *Bắn $\succ$ Đuổi $\succ$ Lùng sục $\succ$ Tuần tra* của Chaser và *Nấp $\succ$ Chạy trốn $\succ$ Đi dạo* của Runner là quy tắc ưu tiên bất biến).
2. **Stochastic / Weighted Random BT (Ngẫu nhiên có trọng số):** Nút `RandomSelector` chọn nhánh con theo phân phối xác suất. Trong dự án, tính ngẫu nhiên không đặt ở tầng chọn nhánh của cây mà được đặt ở tầng **lấy mẫu hình học bên trong hành động** (như chọn ngẫu nhiên góc đi tuần `Wander` hoặc góc lệch phân thân `Decoy`), giúp giữ cho cấu trúc cây hoàn toàn tất định khi chạy kiểm thử tự động.
3. **Utility-based BT (Kết hợp điểm hữu ích):** Nút cha yêu cầu mọi nhánh con tính điểm số thực rồi chọn nhánh cao điểm nhất. Như đã phân tích ở mục 2.1.2, với cây hành vi 3–4 mức ưu tiên rõ rệt, `Priority / Deterministic BT` trực quan và tiết kiệm tính toán hơn nhiều so với việc định nghĩa hàm điểm cho từng nhánh.

#### 2.2.4. Phân loại theo kiến trúc dữ liệu và bộ nhớ trong Unity C# (Architecture)
Trong môi trường Unity sử dụng ngôn ngữ C# có cơ chế thu gom rác tự động (*Garbage Collection – GC*), cách tổ chức bộ nhớ của Behavior Tree được chia làm ba mức (Bảng 2.6):

*Bảng 2.6. So sánh các biến thể kiến trúc dữ liệu và bộ nhớ BT trong Unity C#*

| Kiến trúc bộ nhớ | Cách cấp phát cây & lưu trạng thái | Ưu điểm | Hạn chế | Quy mô NPC phù hợp |
| :--- | :--- | :--- | :--- | :--- |
| **1. Instanced BT** *(Cổ điển)* | Mỗi NPC khởi tạo một bản sao cây riêng trong RAM và lưu trạng thái thực thi ngay trên các trường của Node. | Dễ cài đặt trực tiếp khi viết các lớp Node kế thừa truyền thống. | Tốn RAM nếu có hàng trăm NPC; các Node bị dính trạng thái (*stateful*) nên khó kiểm thử độc lập. | Quy mô nhỏ (dưới vài chục NPC). |
| **2. Shared / Stateless BT** *(Tách trạng thái ra Context / Blackboard)* | Các Node hoàn toàn không lưu trạng thái thực thi của NPC (*Stateless*), chỉ nhận các hàm tĩnh thao tác trên đối tượng `Blackboard` riêng của từng NPC. | Tách biệt sạch sẽ giữa cấu trúc cây và dữ liệu; các Node không phát sinh rác bộ nhớ (*zero per-tick GC allocation*). | Cần truyền tham chiếu `Blackboard` qua hàm `Tick(Blackboard bb)`. | Từ vài NPC đến hàng trăm NPC cùng loại. |
| **3. Data-Oriented BT** *(Mảng phẳng / ECS)* | Chuyển toàn bộ cây thành mảng `struct` hoặc `NativeArray` liên tục trong bộ nhớ để tận dụng CPU Cache và chạy đa luồng (Unity Jobs / Burst). | Tốc độ xử lý cực đại cho số lượng tác tử khổng lồ. | Mã nguồn rất phức tạp, mất tính hướng đối tượng, không thể dùng delegate C# linh hoạt. | Hàng nghìn đơn vị cùng lúc (game RTS, Horde Survival). |

**Phương án kết hợp của dự án:** Vì mỗi trận đấu của *ChaseGame* có quy mô cố định **8 nhân vật (1 Player + 7 NPC, hoặc tối đa 8 NPC kèm một vài phân thân `Decoy` ngắn hạn)** và mỗi cây chỉ có **9 nút**, đề tài áp dụng kiến trúc **lai giữa Instanced Tree và Stateless Delegate Nodes**:
- Mỗi `BehaviourTreeBrain` khi khởi tạo đầu trận (`OnBuild()`) tạo một cây gồm 9 đối tượng Node nhẹ trong bộ nhớ (chỉ khởi tạo đúng 1 lần duy nhất lúc spawn, không cấp phát thêm bất kỳ Node nào trong suốt trận đấu).
- Tuy nhiên, toàn bộ các lớp Node (`Selector`, `Sequence`, `ConditionNode`, `ActionNode`) được thiết kế **hoàn toàn phi trạng thái (*Stateless*)**: chúng chỉ giữ mảng con `Node[]` hoặc con trỏ hàm `Func<Blackboard, ...>` trỏ tới các phương thức tĩnh (`static`), còn toàn bộ dữ liệu ngữ cảnh và trạng thái nhớ được đẩy 100% sang đối tượng `Blackboard` riêng của từng NPC.

#### 2.2.5. Phân loại theo cấu trúc đồ thị và lai ghép (Topology & Hybrid)
Xét theo cấu trúc đồ thị và sự lai ghép, đề tài sử dụng **Cây hành vi phân cấp thuần túy (*Pure Behavior Tree*)**, không sử dụng *Behavior Graph* (đồ thị cho phép gộp nhánh) và không sử dụng *Hybrid FSM + BT* (dùng FSM ở tầng cao bọc các BT nhỏ ở tầng thấp). Lý do là toàn bộ vòng đời chiến thuật của Chaser và Runner trong một trận đấu 90 giây đều nằm trong cùng một chế độ đối kháng trực tiếp, chỉ cần một cây `Selector` 2–3 tầng là đã biểu diễn trọn vẹn mà không cần thêm một lớp FSM bọc ngoài. Hệ thống FSM được xây dựng trong thư mục `Assets/Scripts/AI/Fsm/` của dự án hoàn toàn là một **kiến trúc độc lập song song (`BrainKind.Fsm`)** dùng để đối chứng khoa học với `BrainKind.BehaviourTree`.

#### 2.2.6. Đánh giá tổng hợp và lựa chọn phương án kỹ thuật BT cho dự án
Từ toàn bộ phân tích ở mục 2.1 và 2.2, đề tài chốt phương án kỹ thuật cho hệ thống AI NPC của *ChaseGame* như sau:
- **Kiến trúc ra quyết định chủ đạo:** **Pure Behavior Tree (Cây hành vi thuần túy)**, được đặt đối chứng thực nghiệm trực tiếp với **Pure Finite State Machine (Máy trạng thái hữu hạn bảng chuyển tiếp tường minh)**.
- **Cơ chế thực thi (*Execution Model*):** **Tick-based / Polling BT có điều tiết nhịp (*Throttled Polling* ở tần số `TickRateHz = 8 Hz`, $\Delta t = 0,125\text{s}$) kết hợp Lệch pha ngẫu nhiên (*Phase Desynchronization*)**.
- **Logic chọn nhánh (*Decision Logic*):** **Priority / Deterministic BT** (sử dụng `Selector` và `Sequence` thứ tự ưu tiên cố định từ trái sang phải).
- **Kiến trúc dữ liệu & bộ nhớ (*Architecture*):** **Instanced Tree kết hợp Stateless Delegate Nodes và bộ nhớ `Blackboard` riêng cho từng NPC**.

---

### 2.3. Nghiên cứu các thuật toán nhận thức, chọn hướng và chống dao động trạng thái cho NPC đuổi bắt

Một cây hành vi dù có cấu trúc tốt đến đâu cũng sẽ điều khiển NPC một cách ngây ngô hoặc giật cục nếu dữ liệu đầu vào từ cảm biến (`Sensor`) bị nhiễu và các hàm hành động (`Actions`) chọn điểm đích kém thông minh. Mục này nghiên cứu nguyên lý toán học và hình học của bốn nhóm thuật toán bổ trợ cho Behavior Tree trong *ChaseGame*.

#### 2.3.1. Bài toán nhận thức thị giác có vật cản che khuất (Line-of-Sight Raycast)
Gọi vị trí chân của NPC quan sát là $\mathbf{p}_{\text{self}} \in \mathbb{R}^3$ và vị trí chân của ứng viên mục tiêu là $\mathbf{p}_{\text{target}} \in \mathbb{R}^3$. Khoảng cách phẳng trên mặt đất $XZ$ được tính bằng:
$$d_{XZ}(\mathbf{p}_{\text{self}}, \mathbf{p}_{\text{target}}) = \sqrt{(x_{\text{target}} - x_{\text{self}})^2 + (z_{\text{target}} - z_{\text{self}})^2}$$

Để kiểm tra mục tiêu trong bán kính tầm nhìn có bị tường hay chướng ngại vật bản đồ che khuất hay không, hệ thống nâng cao độ hai đầu mút lên ngang tầm mắt $h_{\text{eye}}$ (`eyeHeight = 0,6m`):
$$\mathbf{o} = \mathbf{p}_{\text{self}} + (0, h_{\text{eye}}, 0), \quad \mathbf{t} = \mathbf{p}_{\text{target}} + (0, h_{\text{eye}}, 0), \quad \mathbf{u} = \frac{\mathbf{t} - \mathbf{o}}{\|\mathbf{t} - \mathbf{o}\|}$$

Nếu bắn tia `Physics.Raycast` trực tiếp từ tâm $\mathbf{o}$, hai lỗi vật lý thường xảy ra: (1) tia chạm ngay vào mặt trong của `CharacterController` collider của chính bản thân NPC (bán kính $r = 0,35\text{m}$), và (2) một nhân vật đồng đội chạy ngang qua trước mặt sẽ chặn mất tia nhìn, làm NPC "mù" mục tiêu phía sau đồng đội. Để giải quyết triệt để:
- Điểm xuất phát của tia được dịch tiến về phía mục tiêu một khoảng tịnh tiến an toàn $c_{\text{body}} = 0,45\text{m} > r$ (`bodyClearance`): $\mathbf{o}' = \mathbf{o} + c_{\text{body}} \cdot \mathbf{u}$.
- Khi tia chạm phải một vật thể `hit.collider`, hệ thống kiểm tra xem vật thể đó có thuộc về một thực thể `Character` hay không; nếu là nhân vật thì coi như không bị chắn địa hình, chỉ khi chạm vào tường/vật cản tĩnh thuộc `ObstacleMask` mới kết luận bị khuất tầm nhìn (`HasLineOfSight = false`).

#### 2.3.2. Bài toán nhảy mục tiêu và thuật toán khóa mục tiêu có độ bám dính (Target Stickiness & Retain Radius)
Để ngăn chặn hiện tượng Chaser quay đầu đổi mục tiêu liên tục khi có hai Runner đứng ở khoảng cách xấp xỉ nhau, thuật toán chọn mục tiêu gần nhất `Sensor.NearestVisible` kết hợp hai cơ chế ổn định (Hình 2.4a):
1. **Nới rộng bán kính giữ dấu (*Retain Radius Hysteresis*):** Một mục tiêu mới chưa được chọn ở nhịp trước phải nằm trong bán kính tầm nhìn cơ sở $R_{\text{vision}}$ (mặc định $12,0\text{m}$) mới được xét duyệt. Tuy nhiên, nếu ứng viên $i$ chính là mục tiêu đang bị khóa từ nhịp trước (`currentTarget`), bán kính cho phép giữ dấu được nới rộng thêm hệ số $\alpha_{\text{retain}} = 1,15$:
   $$R_{\text{max}}(i) = \begin{cases} 1,15 \times R_{\text{vision}} = 13,8\text{m} & \text{nếu } i = \text{currentTarget} \\ R_{\text{vision}} = 12,0\text{m} & \text{nếu } i \ne \text{currentTarget} \end{cases}$$
2. **Trọng số thiên vị khoảng cách bình phương (*Stickiness Bias*):** Thay vì so sánh trực tiếp khoảng cách bình phương $d_i^2 = \|\mathbf{p}_i - \mathbf{p}_{\text{self}}\|^2$, mỗi ứng viên hợp lệ (nằm trong $R_{\text{max}}(i)$ và thỏa mãn `HasLineOfSight`) được gán một điểm chi phí hiệu dụng $\text{Score}_i$:
   $$\text{Score}_i = \begin{cases} \beta_{\text{stick}} \cdot d_i^2 = 0,64 \cdot d_i^2 & \text{nếu } i = \text{currentTarget} \\ 1,00 \cdot d_i^2 & \text{nếu } i \ne \text{currentTarget} \end{cases}$$
   Hệ thống chọn ứng viên có $\text{Score}_i$ nhỏ nhất. Vì $\sqrt{0,64} = 0,80$, công thức này đảm bảo một mục tiêu mới phải đứng **gần hơn ít nhất $20\%$ khoảng cách thực tế** so với mục tiêu đang đuổi thì Chaser mới chịu đổi mục tiêu.

#### 2.3.3. Bài toán giật trạng thái ở rìa vùng đe dọa và cơ chế trễ hai ngưỡng (Flee Hysteresis)
Tương tự, đối với NPC Chạy trốn (`Runner`), điều kiện `ThreatNear(Blackboard bb)` không dùng một ngưỡng khoảng cách cố định mà sử dụng cờ trạng thái nhớ `bb.IsFleeing` trên `Blackboard` cùng hai ngưỡng bán kính tách biệt (Hình 2.4b):
- **Ngưỡng bắt đầu chạy trốn (*Entry Threshold*):** Khi đang ở trạng thái an toàn (`IsFleeing == false`), Runner chỉ chuyển sang trạng thái bị đe dọa khi khoảng cách phẳng tới Chaser gần nhất $d_{\text{threat}} \le R_{\text{enter}} = R_{\text{threat}}$ ($9,0\text{m}$).
- **Ngưỡng kết thúc chạy trốn (*Exit Threshold*):** Một khi đã bước vào trạng thái chạy trốn (`IsFleeing == true`), Runner sẽ duy trì việc chạy trốn/ẩn nấp cho đến khi kéo giãn khoảng cách vượt ra ngoài ngưỡng thoát $R_{\text{exit}} = \gamma_{\text{exit}} \cdot R_{\text{threat}} = 1,35 \times 9,0\text{m} = 12,15\text{m}$ (hoặc mất hoàn toàn dấu vết Chaser):
  $$\text{IsFleeing}^{(t)} = \begin{cases} \text{True} & \text{nếu } \text{IsFleeing}^{(t-1)} = \text{False} \land d_{\text{threat}} \le R_{\text{threat}} \\ \text{True} & \text{nếu } \text{IsFleeing}^{(t-1)} = \text{True} \land d_{\text{threat}} \le 1,35 \cdot R_{\text{threat}} \\ \text{False} & \text{trong các trường hợp còn lại} \end{cases}$$

Khoảng đệm trễ $\Delta R = 12,15\text{m} - 9,0\text{m} = 3,15\text{m}$ triệt tiêu hoàn toàn hiện tượng giật trạng thái qua lại giữa *Chạy trốn* và *Đi dạo*.

```mermaid
flowchart LR
    subgraph STICKINESS["(a) Khóa mục tiêu có độ bám dính (Chaser Sensor)"]
        direction TB
        C_SELF(("Chaser"))
        T_CURR["Mục tiêu đang đuổi A<br/>d_A = 9,0m → Score_A = 0,64 × 81 = 51,84<br/>(Bán kính giữ dấu: 13,8m)"]
        T_NEW["Mục tiêu mới xuất hiện B<br/>d_B = 8,0m → Score_B = 1,00 × 64 = 64,00<br/>(Bán kính phát hiện: 12,0m)"]
        C_SELF -->|"Giữ nguyên mục tiêu A<br/>vì Score_A < Score_B"| T_CURR
        C_SELF -.->|"Bỏ qua B dù B gần hơn 1m"| T_NEW
    end

    subgraph HYSTERESIS["(b) Cơ chế trễ hai ngưỡng chạy trốn (Runner Flee Hysteresis)"]
        direction TB
        R_STATE_SAFE["Trạng thái An toàn (Wander)<br/>IsFleeing = false"]
        R_STATE_FLEE["Trạng thái Đe dọa (Hide / Flee)<br/>IsFleeing = true"]

        R_STATE_SAFE -->|"Kích hoạt khi d ≤ R_enter (9,0m)"| R_STATE_FLEE
        R_STATE_FLEE -->|"Chỉ thoát khi d > R_exit (12,15m)<br/>(Vùng đệm chống giật 3,15m)"| R_STATE_SAFE
    end

    style T_CURR fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style R_STATE_FLEE fill:#ffcdd2,stroke:#c62828,stroke-width:2px,color:#000
    style R_STATE_SAFE fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
```
*Hình 2.4. Minh họa hình học thuật toán `Sensor`: vùng bám dính mục tiêu (`Stickiness & RetainRadius`) và hai ngưỡng chạy trốn (`Flee Hysteresis`)*

#### 2.3.4. Các thuật toán hình học chọn hướng trên NavMesh (Multi-angle Flee, Cover Point, Search Sweep, Forward-biased Wander)
Khi đã xác định được hành vi cần thực hiện, bốn thuật toán lấy mẫu hình học trên `NavMesh` giúp NPC di chuyển thông minh trong địa hình có nhiều tường chắn (Hình 2.5):

1. **Thuật toán quét 7 góc thoát hiểm (`RunnerActions.PickBestFleePoint`):**
   - Nếu Runner chỉ đơn thuần lấy một điểm ngược hướng Chaser ($\mathbf{u}_{\text{away}} = \text{Normalize}(\mathbf{p}_{\text{self}} - \mathbf{p}_{\text{threat}})$ ở góc $0^\circ$), khi bị dồn sát tường hoặc góc bản đồ, điểm chiếu sẽ rơi ra ngoài `NavMesh` hoặc sát chân tường khiến Runner chạy đâm đầu vào tường và đứng kẹt.
   - Giải pháp là quét một quạt gồm **7 góc lệch ngang** $\theta_k \in \{0^\circ, +40^\circ, -40^\circ, +80^\circ, -80^\circ, +120^\circ, -120^\circ\}$ quanh trục thoát hiểm $\mathbf{u}_{\text{away}}$ (có cộng thêm góc lệch $\pm 50^\circ \sim 55^\circ$ nếu là phân thân `Decoy` để phân thân tự động tách hướng chạy khỏi bản gốc). Với mỗi góc $\theta_k$, lấy điểm thử ở khoảng cách $D_{\text{flee}} = 6\text{m}$, chiếu xuống `NavMesh.SamplePosition` và chấm điểm hợp lệ theo công thức:
     $$V(\mathbf{p}_k) = d_{XZ}(\mathbf{p}_k, \mathbf{p}_{\text{threat}}) - 0,35 \cdot d_{XZ}(\mathbf{p}_k, \mathbf{p}_{\text{ideal}})$$
     Điểm $\mathbf{p}_k$ nào nằm trên `NavMesh`, cách xa vị trí hiện tại ít nhất $1,25\text{m}$ và đạt điểm $V(\mathbf{p}_k)$ cao nhất (vừa kéo giãn tối đa khoảng cách với Chaser, vừa ít lệch khỏi hướng chạy thẳng nhất) sẽ được chọn làm đích đến.

2. **Thuật toán lấy mẫu tìm điểm ẩn nấp khuất tầm nhìn (`RunnerActions.TryFindCoverPoint`):**
   - Khi bị Chaser đe dọa, trước khi chạy trốn ngoài khoảng trống, Runner quét $M = 12$ tia phân bố đều $360^\circ$ ($\phi_m = m \cdot \frac{360^\circ}{M}$) ở các vòng bán kính quanh mình trong phạm vi `CoverSearchRadius` ($10,0\text{m}$).
   - Một điểm mẫu $\mathbf{c}_m$ trên `NavMesh` được công nhận là **điểm ẩn nấp hợp lệ (*Valid Cover Point*)** nếu thỏa mãn đồng thời ba điều kiện: (1) đường nhìn thẳng từ vị trí Chaser $\mathbf{p}_{\text{threat}}$ tới $\mathbf{c}_m$ ở độ cao mắt bị chặn bởi vật cản địa hình (`Physics.Raycast` trúng tường thuộc `SightMask`); (2) điểm $\mathbf{c}_m$ không nằm gần Chaser hơn vị trí hiện tại của Runner; và (3) trong các ứng viên thỏa mãn, chọn điểm có quãng đường di chuyển từ Runner tới đó hợp lý nhất để nhanh chóng cắt đứt tầm nhìn của Chaser.

3. **Thuật toán sinh cụm điểm lùng sục khi mất dấu (`ChaserActions.GenerateSearchPoints` & `SearchStep`):**
   - Trong suốt quá trình rượt đuổi (`ChaseTarget`) hoặc bắn (`AimAndShoot`), Chaser luôn cập nhật tọa độ nhìn thấy cuối cùng của mục tiêu vào `bb.Destination`.
   - Ngay ở nhịp tick mà mục tiêu khuất sau tường (`HasTarget == false` nhưng nhịp trước `ChaserHadTarget == true`), thay vì quay về đi tuần ngẫu nhiên ngay lập tức, Chaser kích hoạt hành vi **Lùng sục (`Search`)**: đầu tiên di chuyển tới đúng vị trí nhìn thấy cuối cùng $\mathbf{p}_{\text{last}}$, đồng thời sinh ra $K = 4$ điểm quét trên `NavMesh` phân bố đều theo các góc phần tư quanh $\mathbf{p}_{\text{last}}$ trong bán kính `SearchRadius` ($4,0\text{m}$). Chaser lần lượt đi tuần qua 4 điểm này trong thời gian tối đa `SearchDurationSeconds` ($6,0\text{s}$); nếu phát hiện lại mục tiêu ở bất kỳ nhịp nào thì lập tức hủy lùng sục để quay lại đuổi/bắn.

4. **Thuật toán đi tuần có quán tính hướng nhìn (`AIActions.Wander` & `TryRandomPoint`):**
   - Khi lấy mẫu điểm đi tuần mới trong bán kính `WanderRadius` ($6,0\text{m}$), thuật toán ép khoảng cách tối thiểu $d_{\text{min}} = \max(2,2\text{m}, 0,45 \cdot R)$ và trong 5/8 lần thử đầu tiên chỉ lấy góc ngẫu nhiên trong hình quạt phía trước mặt nhân vật $[-95^\circ, +95^\circ]$. Chỉ khi nhân vật đang đối diện sát tường mới mở rộng góc lấy mẫu ra $360^\circ$, giúp bước đi dạo luôn có quán tính tiến về phía trước tự nhiên.

```mermaid
flowchart LR
    subgraph COVER_SEARCH["(a) Tìm điểm nấp sau vật cản (TryFindCoverPoint)"]
        direction TB
        THREAT_A(("Chaser<br/>(Đe dọa)"))
        WALL["Chướng ngại vật / Tường chắn"]
        RUNNER_A(("Runner"))
        COVER_PT["Điểm nấp hợp lệ C*<br/>(Tia nhìn từ Chaser tới C*<br/>bị Tường chặn)"]

        RUNNER_A -->|"Quét 12 hướng trên NavMesh<br/>(Bán kính 10m) → Chọn C*"| COVER_PT
        THREAT_A -.->|"Raycast LOS bị chặn"| WALL
        WALL -.-x|"Khuất tầm nhìn"| COVER_PT
    end

    subgraph MULTI_FLEE["(b) Quét 7 góc chạy trốn khi không có chỗ nấp (PickBestFleePoint)"]
        direction TB
        THREAT_B(("Chaser")) -->|"Hướng đuổi"| RUNNER_B(("Runner"))
        RUNNER_B -.->|"Góc 0°: Vướng tường ngoài NavMesh (Loại)"| FAIL_PT["X Tường chắn"]
        RUNNER_B ==>|"Quét ±40°, ±80°, ±120°<br/>→ Chọn góc +40° tối ưu trên NavMesh"| BEST_PT["Đích thoát hiểm P*"]
    end

    style COVER_PT fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style BEST_PT fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style FAIL_PT fill:#ffcdd2,stroke:#c62828,stroke-width:2px,color:#000
```
*Hình 2.5. Minh họa thuật toán tìm điểm nấp khuất tầm nhìn (`TryFindCoverPoint`) và quét 7 góc thoát hiểm (`PickBestFleePoint`) trên `NavMesh`*

Bảng 2.7 tổng hợp các hiện tượng bất thường của NPC và giải pháp thuật toán được nghiên cứu ở mục này.

*Bảng 2.7. Tổng hợp các hiện tượng bất thường trong nhận thức/di chuyển của NPC và giải pháp thuật toán khắc phục*

| Hiện tượng bất thường | Nguyên nhân kỹ thuật gốc | Giải pháp thuật toán đề xuất | Tham số điều khiển chuẩn |
| :--- | :--- | :--- | :--- |
| **Đồng đội che khuất tầm nhìn hoặc tự chạm collider bản thân** | Tia `Raycast` xuất phát từ tâm nhân vật và dừng lại ở mọi collider đầu tiên chạm phải. | Dịch điểm đầu tia theo hướng mục tiêu (`bodyClearance`) và bỏ qua collider của thực thể `Character`. | `eyeHeight = 0,6m`, `bodyClearance = 0,45m` |
| **Chaser quay mặt đổi mục tiêu liên tục (*Target Flickering*)** | So sánh khoảng cách Euclid thuần túy khi 2 Runner đứng cách đều Chaser. | Nhân trọng số thiên vị khoảng cách bình phương cho mục tiêu hiện tại và nới bán kính giữ dấu. | `StickinessSqrBias = 0,64` (20%), `RetainMultiplier = 1,15x` |
| **Runner giật trạng thái ở rìa vùng đe dọa (*State Thrashing*)** | Dùng chung một ngưỡng khoảng cách đơn ($9,0\text{m}$) để bật và tắt trạng thái chạy trốn. | Cơ chế trễ hai ngưỡng (*Flee Hysteresis*) lưu cờ `IsFleeing` trên `Blackboard`. | $R_{\text{enter}} = 9,0\text{m}$, $R_{\text{exit}} = 1,35 \times 9,0 = 12,15\text{m}$ |
| **Runner chạy đâm đầu vào tường khi bị dồn góc** | Chỉ lấy duy nhất 1 điểm chạy trốn ở góc $0^\circ$ ngược hướng Chaser. | Quét quạt 7 góc thoát hiểm trên `NavMesh` và chấm điểm kết hợp khoảng cách xa Chaser. | Góc $\{0^\circ, \pm 40^\circ, \pm 80^\circ, \pm 120^\circ\}$ |
| **Runner chỉ chạy ngoài đường trống, dễ bị bắn trúng** | Thiếu nhận thức về các vật cản địa hình có thể che đường đạn trứng của Chaser. | Quét mẫu đa hướng tìm điểm trên `NavMesh` mà tia `Raycast` từ Chaser tới đó bị tường chặn. | `CoverSearchRadius = 10m`, `CoverSampleCount = 12` |
| **Chaser bỏ cuộc quay đầu $180^\circ$ ngay khi mục tiêu khuất góc tường** | Khi `CurrentTarget == null`, cây hành vi rơi thẳng xuống nhánh `Wander` lấy điểm ngẫu nhiên mới. | Ghi nhớ tọa độ thấy cuối vào `Destination` và sinh 4 điểm lùng sục quanh đó trong thời gian cố định. | `SearchDuration = 6s`, `SearchPoints = 4`, `Radius = 4m` |
| **NPC đi tuần quay đầu liên tục tại chỗ** | Lấy mẫu ngẫu nhiên $360^\circ$ trong hình tròn `insideUnitCircle` không có khoảng cách tối thiểu. | Ràng buộc khoảng cách tối thiểu và ưu tiên lấy mẫu trong hình quạt $\pm 95^\circ$ phía trước mặt. | $d_{\text{min}} = \max(2,2\text{m}, 0,45R)$, quạt $\pm 95^\circ$ (5/8 lần thử) |

#### 2.3.5. Phương pháp kiểm định và đo đạc thực nghiệm kiến trúc AI
Để đánh giá hệ thống AI một cách khách quan mà không phụ thuộc vào cảm tính chủ quan của người quan sát, đề tài thiết kế quy trình kiểm định gồm 3 tầng độc lập:
1. **Tầng 1 – Kiểm thử đơn vị và kịch bản tình huống có kiểm soát (*Unit & Scenario Verification*):**
   - Trong EditMode: Kiểm tra logic thuần của từng nút BT (`Selector`, `Sequence`, `ConditionNode`, `ActionNode`), bảng chuyển tiếp `StateMachine`, công thức toán học của `Sensor` và `CharacterMovement` bằng dữ liệu giả lập (`Blackboard` dựng sẵn).
   - Trong PlayMode: Dựng mặt phẳng `NavMesh` và tường chắn ngay lúc chạy, đặt 1 Chaser và 1 Runner vào 10 kịch bản tình huống chuẩn hóa (`C1–C5` cho Chaser và `R1–R5` cho Runner). Mỗi kịch bản được tham số hóa theo loại bộ não (`BrainKind.BehaviourTree` và `BrainKind.Fsm`) để chứng minh cả hai kiến trúc đều vượt qua 100% các bài kiểm tra hành vi.
2. **Tầng 2 – Mô phỏng tự động toàn trận (*Automated Full-Match Simulation*):**
   - Chạy tự động các trận đấu gồm **8 NPC hoàn toàn tự động (4 Chaser AI đấu 4 Runner AI)** trên bản đồ thật `Game.unity` ở tốc độ thời gian tăng tốc đã được kiểm định ($3\times$, sau khi đối chiếu phân bố kết quả với $1\times$).
   - Thiết lập đầy đủ 4 tổ hợp cặp đấu chéo (`bt_bt`, `fsm_fsm`, `bt_fsm`, `fsm_bt`), mỗi cặp 30 trận (tổng cộng 120 trận cho giai đoạn cơ sở *Baseline* và 120 trận cho giai đoạn sau mở rộng *Extended*). Ghi nhận tự động ra tệp CSV: phe thắng, số Runner bị bắt, thời điểm bắt đầu tiên/cuối cùng, thời gian thực thi cảm biến (`sense_ms`), thời gian ra quyết định (`decide_ms`) và số lần chuyển đổi hành vi mỗi phút (`switches/min`).
3. **Tầng 3 – Đo đạc chi phí mở rộng mã nguồn và chuỗi quy mô tăng dần (*Extension Cost & Scaling Series*):**
   - Tách riêng phần thư viện hành động dùng chung ra một commit độc lập, sau đó thực hiện 4 commit riêng biệt chỉ chứa phần thay đổi ở tầng ra quyết định khi thêm hành vi `Search` (cho Chaser BT và Chaser FSM) và hành vi `Hide` (cho Runner BT và Runner FSM) để đo chính xác số nút, số chuyển tiếp và số dòng code (`LOC`) tăng thêm.
   - Sử dụng bộ sinh mô hình tổng hợp `PriorityModel` để đo kích thước cấu trúc và thời gian chọn nhánh (`ns/tick`) trên toàn dải $N = 2\dots 10$ hành vi, đồng thời kiểm chứng vét cạn rằng ở mọi tổ hợp $2^{N-1}$ cờ điều kiện và mọi trạng thái xuất phát, tất cả các mô hình đều chọn đúng một hành vi như nhau.

---

### 2.4. Tiểu kết chương

Từ các phân tích lý thuyết, phân loại biến thể và đối chiếu định tính – định lượng ở mục 2.1, 2.2 và 2.3, đề tài tổng hợp các phương pháp kỹ thuật được lựa chọn để đưa vào thiết kế và cài đặt cho trò chơi *ChaseGame* tại Bảng 2.8.

*Bảng 2.8. Tổng hợp các phương pháp và kỹ thuật được lựa chọn để áp dụng vào hệ thống ChaseGame*

| Bài toán kỹ thuật | Phương pháp được lựa chọn | Lý do lựa chọn chính | Mục triển khai ở Phần 3 |
| :--- | :--- | :--- | :---: |
| **Kiến trúc thực thể & điều khiển chuyển động** | Tách biệt **Brain – Body** kết hợp **Hybrid Movement** (`Mode.Direction` & `Mode.Agent`) | Cho phép 1 Prefab duy nhất thích ứng với cả Player, NPC thường và phân thân `Decoy`; đồng nhất va chạm vật lý `CharacterController`. | `3.1.2`, `3.1.3`, `3.1.4` |
| **Kiến trúc ra quyết định chủ đạo của NPC** | **Pure Behavior Tree** theo logic **Priority / Deterministic BT** (`Selector`, `Sequence`) | Độ phức tạp cấu trúc tăng tuyến tính $\mathcal{O}(N)$ ($3N-1$ nodes), tính mô-đun cao, dễ chèn thêm hành vi mới và dễ kiểm thử hộp trắng. | `3.2.2`, `3.2.6`, `3.2.7` |
| **Cơ chế thực thi cây hành vi (*Execution Model*)** | **Tick-based / Polling BT có điều tiết nhịp ($8\text{ Hz}$)** và **Lệch pha ngẫu nhiên** | Tương thích tự nhiên với dữ liệu vị trí/tầm nhìn 3D biến thiên liên tục; giảm ~90% số lần duyệt so với Polling mỗi frame; độ trễ $< 125\text{ ms}$, chi phí $< 0,035\text{ ms/tick}$, không cần bộ máy `Observer Abort` phức tạp. | `3.2.1`, `3.2.2` |
| **Kiến trúc bộ nhớ & trạng thái thực thi** | **Instanced Tree** kết hợp **Stateless Delegate Nodes** và bộ nhớ **Blackboard** | Khởi tạo cây 1 lần lúc spawn, các Node thuần C# không giữ trạng thái và không sinh rác GC mỗi nhịp; toàn bộ trạng thái nhớ lưu tập trung trên `Blackboard`. | `3.2.2`, `3.2.3` |
| **Nhận thức thị giác & chống dao động trạng thái** | `Raycast` LOS có dịch điểm gốc (`bodyClearance`), **Target Stickiness** ($0,64$) và **Flee Hysteresis** ($1,35\times$) | Ngăn chặn đồng đội che tầm nhìn, triệt tiêu hoàn toàn hiện tượng Chaser nhảy mục tiêu và Runner giật trạng thái ở rìa bán kính đe dọa. | `3.2.4`, `3.2.7` |
| **Chọn hướng chiến thuật trên `NavMesh`** | Quét 12 hướng tìm chỗ nấp (`TryFindCoverPoint`), quét 7 góc thoát hiểm (`PickBestFleePoint`), quét 4 điểm lùng sục (`Search`) và đi tuần quạt $\pm 95^\circ$ | Giúp NPC lợi dụng vật cản để cắt tầm nhìn, không đâm vào tường khi bị dồn góc, không bỏ cuộc ngay khi mất dấu và đi tuần có quán tính tự nhiên. | `3.2.5`, `3.2.6`, `3.2.7` |
| **Kiến trúc đối chứng thực nghiệm** | **Pure Finite State Machine** (`StateMachine`, bảng `FsmTransition` tường minh) dùng chung `AIBrain`, `Sensor` và `Actions` | Cô lập hoàn toàn biến số thực nghiệm vào tầng ra quyết định để đo đạc chính xác sự khác biệt định lượng giữa BT và FSM ở Phần 4. | `3.2.8`, `3.2.9` |

Phần 3 tiếp theo sẽ trình bày chi tiết cách thức toàn bộ các lựa chọn kỹ thuật trên được hiện thực hóa thành mã nguồn của tựa game *ChaseGame*.

---

## PHẦN 3: THIẾT KẾ VÀ XÂY DỰNG HỆ THỐNG GAME & AI NPC

Phần này trình bày chi tiết thiết kế và cài đặt tựa game **ChaseGame** cùng hệ thống AI điều khiển NPC. Theo đúng bố cục hai tầng chuẩn hóa: Mục 3.1 trình bày thiết kế trò chơi dưới dạng Tài liệu thiết kế game (GDD) và cách xây dựng các phân hệ gameplay nền tảng (kiến trúc tách biệt Brain – Body, cơ chế di chuyển lai Hybrid Movement, điều khiển Camera Orbit, bộ ba kỹ năng chiến thuật, hệ thống lồng giam vật lý tại chỗ và vòng đời trận đấu); Mục 3.2 trình bày chi tiết việc thiết kế và cài đặt hệ thống AI NPC dựa trên **Tick-based / Polling Behavior Tree** cùng bộ máy **Finite State Machine** đối chứng.

### 3.1. Thiết kế trò chơi (GDD) và các phân hệ nền tảng

#### 3.1.1. Tổng quan thiết kế trò chơi ChaseGame
**ChaseGame** là tựa game hành động đuổi bắt 3D bất đối xứng (*3D Asymmetric Chase Game*) được phát triển trên Unity 6 (URP), lấy bối cảnh cuộc rượt đuổi kịch tính giữa **Phe Đi săn (Phe Gà / `Team.Chaser`)** và **Phe Chạy trốn (Phe Người / `Team.Runner`)**. Mỗi trận đấu gồm 8 nhân vật chia đều vào hai đội (4 Chaser đấu 4 Runner), trong đó người chơi được phân ngẫu nhiên vào một trong hai phe ở đầu trận và sát cánh cùng 3 NPC đồng đội để đối đầu với 4 NPC phe kia.

Bảng 3.1 tóm tắt các quyết định thiết kế tổng thể của trò chơi, và Bảng 3.2 đối chiếu sự bất đối xứng về thông số và kỹ năng giữa hai phe.

*Bảng 3.1. Tóm tắt thiết kế trò chơi ChaseGame (GDD)*

| Hạng mục | Nội dung thiết kế |
| :--- | :--- |
| **Thể loại** | Hành động đuổi bắt 3D bất đối xứng (*3D Asymmetric Chase Game*), chơi đơn ngoại tuyến kết hợp đa tác tử AI |
| **Nền tảng & Công nghệ** | Unity 6 (`6000.0.72f1`), Universal Render Pipeline (URP 3D), VContainer DI, DOTween, Unity Input System |
| **Quy mô đội hình** | 4 Chaser (Phe Đi săn) đấu 4 Runner (Phe Chạy trốn) — 1 Người chơi (`PlayerBrain`) + 7 NPC (`AIBrain`) |
| **Góc nhìn & Điều khiển** | Góc nhìn thứ 3 dạng quỹ đạo (*3rd-Person Orbit Camera*): Joystick ảo bên trái để di chuyển theo hướng camera, vùng cảm ứng `CameraLookTouchPad` bên phải để xoay camera $360^\circ$, các nút kỹ năng ở góc dưới phải (hỗ trợ đồng thời chuột và phím tắt `WASD`, `Space`/`1`, `E`/`2` trên máy tính) |
| **Vòng lặp một trận đấu (Core Loop)** | Từ `Menu Scene` bấm Chơi $\rightarrow$ Vào `Game Scene` spawn 4v4 & chia phe ngẫu nhiên (50/50) $\rightarrow$ Mở thẻ công bố vai trò (`Role Reveal`) $\rightarrow$ Giai đoạn chạy trước 10 giây (`Head-Start`: khóa Chaser tại vạch xuất phát, Runner tự do tản ra tìm chỗ trốn, 3 giây cuối đếm ngược lớn `3 → 2 → 1 → READY!`) $\rightarrow$ Giai đoạn săn đuổi chính thức 90 giây (`Playing`) $\rightarrow$ Hiện bảng kết quả Thắng/Thua (`MatchEndView`) với tùy chọn Chơi lại hoặc Thoát về Menu |
| **Điều kiện Thắng / Thua** | - **Phe Chaser thắng:** Bắt giam toàn bộ 4 Runner (`AllRunnersJailed == true`) trước hoặc đúng lúc đồng hồ về 0.<br>- **Phe Runner thắng:** Khi hết 90 giây thời gian trận đấu chính mà vẫn còn ít nhất 1 Runner ở trạng thái tự do (`CaptureState.Free`). |
| **Cơ chế bắt giam** | Chaser bắn đạn trứng (`EggProjectile`) trúng Runner tự do sẽ dựng ngay một **Lồng giam vật lý (`Cage`)** tại vị trí đó và khóa Runner ở trạng thái `CaptureState.Jailed` đến hết trận (không có cơ chế giải cứu để giữ nhịp trận đấu 90 giây dứt khoát, số Runner tự do chỉ giảm dần). |
| **Thích ứng thực thể** | Mô hình **Brain – Body Separation** và **Hybrid Movement** cho phép dùng chung một cấu trúc thân xác `Character` cho cả người chơi, NPC điều khiển bằng BT, NPC điều khiển bằng FSM và phân thân mồi nhử `Decoy`. |

*Bảng 3.2. Bảng đối chiếu thông số cơ bản và bộ kỹ năng bất đối xứng giữa hai phe `Team.Chaser` và `Team.Runner`*

| Thuộc tính / Kỹ năng | Phe Đi săn (`Team.Chaser`) | Phe Chạy trốn (`Team.Runner`) | Ý đồ cân bằng thiết kế (Game Balance) |
| :--- | :--- | :--- | :--- |
| **Tốc độ di chuyển cơ bản (`MoveSpeed`)** | **$5,0\text{ m/s}$** (`ChaserStats.asset`) | **$6,0\text{ m/s}$** (`RunnerStats.asset`) | Runner chạy nhanh hơn 20% để không bị bắt dễ dàng trên đường thẳng; buộc Chaser phải biết cắt góc và phối hợp kỹ năng. |
| **Trạng thái trong 10s đầu (`Head-Start`)** | Bị khóa hành động (`IsActionLocked = true`), chỉ được xoay camera quan sát | Tự do di chuyển và sử dụng kỹ năng để rời khu vực xuất phát | Tạo khoảng cách an toàn ban đầu và thời gian cho Runner phân tán vào các góc khuất trên bản đồ. |
| **Kỹ năng Slot 0 (`AbilityIndex = 0`)** | **Bắn đạn trứng (`Gun` / `EggProjectile`)**<br>- Tầm bắn: $6,0\text{m}$<br>- Tốc độ đạn: $14,5\text{ m/s}$<br>- Hồi chiêu: $2,8\text{s}$ | **Tăng tốc (`SpeedBoost`)**<br>- Hệ số tốc độ: $\times 1,65$ ($9,9\text{ m/s}$)<br>- Hiệu lực: $3,0\text{s}$<br>- Hồi chiêu: $5,5\text{s}$ | Vũ khí tầm xa $6\text{m}$ giúp Chaser bù đắp chênh lệch tốc độ chạy bộ; hồi chiêu $2,8\text{s}$ và tốc độ đạn $14,5\text{ m/s}$ cho phép Runner dùng `SpeedBoost` hoặc rẽ góc để né đạn. |
| **Kỹ năng Slot 1 (`AbilityIndex = 1`)** | **Tăng tốc (`SpeedBoost`)**<br>- Hệ số tốc độ: $\times 1,45$ ($7,25\text{ m/s}$)<br>- Hiệu lực: $2,5\text{s}$<br>- Hồi chiêu: $8,0\text{s}$ | **Phân thân mồi nhử (`Decoy`)**<br>- Thời gian tồn tại: $4,0\text{s}$<br>- Hồi chiêu: $7,0\text{s}$<br>- Góc tách hướng AI: $\pm 55^\circ$ | Chaser dùng `SpeedBoost` ($7,25\text{ m/s}$) để áp sát mục tiêu vào tầm bắn $6\text{m}$; Runner dùng `Decoy` tồn tại $4\text{s}$ để hút tầm nhìn và làm Chaser tốn lượt bắn. |

#### 3.1.2. Kiến trúc tổng thể tách biệt Brain – Body và tiêm phụ thuộc VContainer
Toàn bộ mã nguồn của trò chơi được đặt trong một assembly định nghĩa rõ ràng là `ChaseGame.asmdef`, chia thành các không gian tên (*namespaces*) theo từng miền trách nhiệm: `ChaseGame.Characters`, `ChaseGame.Brains`, `ChaseGame.AI`, `ChaseGame.AI.BehaviourTree`, `ChaseGame.AI.Fsm`, `ChaseGame.AI.Actions`, `ChaseGame.Abilities`, `ChaseGame.Match`, `ChaseGame.Input` và `ChaseGame.Infrastructure`.

Thay vì để các lớp tự tìm kiếm nhau qua `FindObjectOfType` hay gắn chặt qua biến tĩnh, dự án sử dụng `GameLifetimeScope` (kế thừa `LifetimeScope` của **VContainer**) làm điểm lắp ráp phụ thuộc trung tâm của cảnh `Game.unity` (Hình 3.1, Bảng 3.3).

```mermaid
flowchart TB
    subgraph DI_SCOPE["GameLifetimeScope (VContainer Dependency Injection)"]
        direction LR
        INPUT["IInputService / IJoystickInput"]
        ROSTER["ITeamRoster → TeamRoster"]
        CAPTURE["ICaptureService → JailService"]
        FACTORY["CharacterFactory & BrainFactory"]
        SPAWN["SpawnManager (IStartable)"]
        MATCH["MatchController (IStartable, ITickable)"]
    end

    SPAWN -->|"1. Khởi tạo 4 Chaser + 4 Runner"| FACTORY
    FACTORY -->|"Instantiate Prefab + Đăng ký Roster +<br/>Cấu hình Gun(ICaptureService)"| BODY["8 Thực thể Character (Body)<br/>(CharacterMovement + CharacterAbilities)"]
    SPAWN -->|"2a. Gắn cho 1 nhân vật người chơi"| P_BRAIN["PlayerBrain<br/>(Đọc Joystick & Camera)"]
    SPAWN -->|"2b. Gắn cho 7 nhân vật NPC<br/>(Chọn BT hoặc FSM qua BrainFactory)"| AI_BRAIN["AIBrain<br/>(ChaserAIBrain / RunnerAIBrain<br/>hoặc ChaserFsmBrain / RunnerFsmBrain)"]

    P_BRAIN -->|"Move(dir) / UseAbility()"| BODY
    AI_BRAIN -->|"MoveTo(dest) / UseAbility()"| BODY
    MATCH -->|"Điều phối giai đoạn trận đấu<br/>(RoleReveal → HeadStart → Playing → Ended)"| BODY
    MATCH -->|"Cập nhật đồng hồ, số Runner, kết quả"| UI["MatchHudView / RoleRevealView / MatchEndView"]

    style DI_SCOPE fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style BODY fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style AI_BRAIN fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
```
*Hình 3.1. Kiến trúc tổng thể các phân hệ trong ChaseGame, mô hình tách biệt Brain – Body và luồng tiêm phụ thuộc VContainer (`GameLifetimeScope`)*

*Bảng 3.3. Các phân hệ chính và đăng ký Dependency Injection trong `GameLifetimeScope`*

| Dịch vụ / Giao diện | Lớp cài đặt cụ thể | Vòng đời (Lifetime) | Trách nhiệm chính trong hệ thống |
| :--- | :--- | :---: | :--- |
| `IJoystickInput` | `UltimateJoystickInput` | Singleton | Lớp Adapter chuyển đổi tín hiệu kéo cần gạt ảo trên màn hình cảm ứng về vector 2D chuẩn. |
| `IInputService` | `InputSystemService` | Singleton | Hợp nhất tín hiệu từ bàn phím (`WASD`) và `IJoystickInput` thành một đầu vào `MoveAxis` duy nhất cho `PlayerBrain`. |
| `ITeamRoster` | `TeamRoster` | Singleton | Quản lý danh sách nhân vật hai đội (`Chasers`, `Runners`, `PlayerCharacter`), cung cấp truy vấn lọc `GetFreeRunners()`, `GetJailedRunners()`, `AllRunnersJailed()`. |
| `ICaptureService` | `JailService` | Singleton | Xử lý nghiệp vụ bắt giam khi đạn trứng trúng Runner: khóa trạng thái `Jailed`, dựng lồng giam vật lý `Cage` tại chỗ và phát sự kiện `OnRunnerCaught`. |
| `CharacterFactory` | `CharacterFactory` | Singleton | Khởi tạo Prefab nhân vật tại điểm xuất phát, tự động đăng ký vào `ITeamRoster` và tiêm `ICaptureService` vào vũ khí `Gun`. |
| `SpawnManager` | `SpawnManager` (`IStartable`) | Singleton | Tung đồng xu chọn phe cho người chơi, gọi `CharacterFactory` sinh 8 nhân vật, gắn `PlayerBrain` cho người chơi và gọi `BrainFactory` gắn `AIBrain` cho 7 NPC, hướng `SimpleFollowCamera` vào người chơi. |
| `MatchController` | `MatchController` (`IStartable`, `ITickable`) | Singleton | Quản lý máy trạng thái vòng đời trận đấu (`HeadStart` $\rightarrow$ `Playing` $\rightarrow$ `Ended`), khóa/mở khóa Chaser, đánh giá thắng/thua qua `MatchEvaluator` và điều khiển HUD. |

Ưu điểm nổi bật của kiến trúc này là **Prefab nhân vật trên đĩa hoàn toàn là một "Thân xác thuần khiết" (*Pure Body*)** — không hề gắn sẵn `PlayerBrain` hay `AIBrain`. Quyết định nhân vật nào là người chơi, nhân vật nào là NPC chạy Behavior Tree hay NPC chạy FSM chỉ được thực hiện lúc vào trận bởi `SpawnManager` và `BrainFactory`.

#### 3.1.3. Thực thể nhân vật (Character) và cơ chế khóa lệnh (Command Gating)
Lớp `Character` (`Assets/Scripts/Characters/Character.cs`) đóng vai trò là mặt tiền (*Facade*) của thân xác vật lý. Mọi bộ não (`PlayerBrain`, `ChaserAIBrain`, `RunnerAIBrain`, `ChaserFsmBrain`, `RunnerFsmBrain`) không bao giờ truy cập trực tiếp vào `NavMeshAgent` hay `CharacterController`, mà bắt buộc phải gửi lệnh qua 5 phương thức của `Character`: `Move(Vector3 direction)`, `MoveTo(Vector3 destination)`, `Stop()`, `UseAbility(int index, Vector3 aimDirection)` và `IsAbilityReady(int index)`.

Để kiểm soát chặt chẽ khi nào một nhân vật được phép hành động, `Character` thiết kế cơ chế **Khóa lệnh tại cổng (*Command Gating*)** dựa trên hai thuộc tính độc lập:
1. **`CaptureState` (`Free` hoặc `Jailed`):** Trạng thái tự do hay đã bị nhốt vào lồng giam.
2. **`IsActionLocked` (`true` hoặc `false`):** Cờ khóa hành động tạm thời do hệ thống trận đấu áp đặt (dùng để khóa toàn bộ phe Chaser đứng yên trong 10 giây chạy trước đầu trận).

Việc tách riêng `IsActionLocked` khỏi `CaptureState.Jailed` là một quyết định thiết kế quan trọng rút ra từ quá trình phát triển: nếu dùng `CaptureState.Jailed` để khóa Chaser ở đầu trận, giao diện HUD sẽ hiển thị nhầm thông báo *"Bạn đã bị bắt"* và kích hoạt nhầm hoạt ảnh ngồi tù của Animator. Từ hai thuộc tính trên, điều kiện tổng quát để nhân vật được phép hành động là:
$$\text{CanAct} \iff (\text{CaptureState} == \text{CaptureState.Free}) \land (\neg \text{IsActionLocked})$$

Khi `CaptureState` chuyển từ `Free` sang `Jailed` hoặc khi `IsActionLocked` được bật lên `true`, hàm setter trong `Character` lập tức gọi `movement?.Stop()` đúng một lần để triệt tiêu toàn bộ vận tốc trượt và xóa đường đi `NavMesh` đang dở. Trong suốt thời gian `CanAct == false`, mọi lệnh `Move`, `MoveTo`, `UseAbility` gửi tới `Character` đều bị chặn ngay ở dòng đầu tiên (*no-op*), đồng thời `AIBrain.Update()` cũng bỏ qua luôn chu kỳ quét cảm biến và duyệt cây hành vi.

#### 3.1.4. Cơ chế di chuyển lai (Hybrid Movement: Mode Direction và Mode Agent)
Đây là cơ chế thích ứng nền tảng thứ nhất của đề tài, được cài đặt trong lớp `CharacterMovement` (`Assets/Scripts/Characters/CharacterMovement.cs`). Bài toán đặt ra là làm thế nào để một thành phần di chuyển duy nhất vừa phục vụ được điều khiển vector hướng liên tục từ cần gạt của người chơi, vừa phục vụ được việc tìm đường tránh vật cản trên `NavMesh` của NPC mà không xảy ra xung đột vật lý giữa `NavMeshAgent` và `CharacterController`.

Giải pháp của dự án là **vô hiệu hóa quyền tự dịch chuyển vị trí và góc xoay của `NavMeshAgent`** ngay trong `Awake()`:
```csharp
agent.updatePosition = false;
agent.updateRotation = false;
```
Sau đó, `CharacterMovement` vận hành một máy trạng thái nội bộ gồm hai chế độ (Hình 3.2, Bảng 3.4):
- **Chế độ 1 – `Mode.Direction` (Dành cho `PlayerBrain` và trạng thái dừng `Stop`):** Khi nhận lệnh `SetMoveDirection(Vector3 direction)`, hệ thống chuyển sang `Mode.Direction`, reset đường đi của `NavMeshAgent` và lấy trực tiếp vector hướng phẳng đã chuẩn hóa làm hướng di chuyển mục tiêu.
- **Chế độ 2 – `Mode.Agent` (Dành cho `AIBrain` của NPC và phân thân `Decoy`):** Khi nhận lệnh `MoveTo(Vector3 destination)`, hệ thống chuyển sang `Mode.Agent`. Để tránh việc cây hành vi gọi `MoveTo` liên tục ở mỗi nhịp tick làm `NavMeshAgent` phải tính toán lại đường đi $A^*$ gây tốn CPU, `CharacterMovement` áp dụng bộ lọc ngưỡng khoảng cách đích: chỉ gọi `agent.SetDestination(destination)` nếu chưa có đích hoặc khoảng cách bình phương giữa đích mới và đích cũ vượt quá ngưỡng $\Delta d^2 = 0,0225\text{ m}^2$ (tương đương độ lệch $0,15\text{m}$).

```mermaid
flowchart TB
    CMD{"Lệnh gửi tới<br/>CharacterMovement"}
    MODE_DIR["Chế độ Mode.Direction<br/>(PlayerBrain gọi SetMoveDirection)"]
    MODE_AGT["Chế độ Mode.Agent<br/>(AIBrain gọi MoveTo)"]

    THROTTLE{"Đích mới lệch > 0,15m<br/>so với đích cũ?"}
    SET_DEST["agent.SetDestination(dest)"]
    STOP_CHK{"ShouldStopAtDestination?<br/>(!pathPending && remaining ≤ stoppingDist)"}
    DESIRED["Trích xuất hướng từ<br/>agent.desiredVelocity"]

    SMOOTH["Làm mượt hướng lái bằng nội suy cầu<br/>SmoothDirection: Vector3.Slerp (rate = 16)"]
    ROTATE["Xoay thân nhân vật mượt trên mặt phẳng XZ<br/>ComputeNextRotation: RotateTowards (540°/s)"]
    MOVE["Dịch chuyển vật lý thống nhất<br/>controller.Move((dir * BaseSpeed * Mult + Gravity) * dt)<br/>& Đồng bộ ngược: agent.nextPosition = transform.position"]

    CMD -->|"SetMoveDirection(dir)"| MODE_DIR
    CMD -->|"MoveTo(dest)"| MODE_AGT

    MODE_AGT --> THROTTLE
    THROTTLE -- "Có" --> SET_DEST --> STOP_CHK
    THROTTLE -- "Không (Giữ path cũ)" --> STOP_CHK
    STOP_CHK -- "Chưa tới đích" --> DESIRED --> SMOOTH
    STOP_CHK -- "Đã tới đích" -->|"dir = Vector3.zero"| SMOOTH
    MODE_DIR --> SMOOTH

    SMOOTH --> ROTATE --> MOVE

    style MODE_DIR fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style MODE_AGT fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style MOVE fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
```
*Hình 3.2. Lưu đồ hoạt động của cơ chế di chuyển lai (Hybrid Movement): phối hợp `Mode.Direction` (Player) và `Mode.Agent` (NPC AI) trên cùng một `CharacterMovement`*

Ở mỗi khung hình `Update()`, cả hai chế độ đều hội tụ về cùng một đường ống toán học vật lý gồm 4 bước:
1. **Kiểm tra dừng dứt khoát tại đích (`ShouldStopAtDestination`):** Ở `Mode.Agent`, khi đường đi đã tính xong (`!pathPending`) và khoảng cách còn lại `remainingDistance <= stoppingDistance` ($0,3\text{m}$), hướng mục tiêu được gán ngay về `Vector3.zero` để chống hiện tượng nhân vật bước lố qua đích (*overshoot*) rồi quay đầu rung lắc tại chỗ. Ngược lại, trích xuất vector hướng đơn vị từ `agent.desiredVelocity`.
2. **Làm mượt hướng lái bằng nội suy cầu (`SmoothDirection`):** Thuật toán tránh va chạm cục bộ RVO của `NavMeshAgent` thường tạo ra các dao động góc nhỏ ở mỗi frame. Hàm `SmoothDirection` lọc bỏ nhiễu cao tần này bằng phép nội suy cầu `Vector3.Slerp` giữa hướng hiện tại $\mathbf{d}_{\text{curr}}$ và hướng mục tiêu $\mathbf{d}_{\text{target}}$ với hệ số làm mượt $k_{\text{smooth}} = 16\text{ s}^{-1}$:
   $$\mathbf{d}_{\text{next}} = \text{Slerp}\left(\mathbf{d}_{\text{curr}}, \mathbf{d}_{\text{target}}, \text{Clamp}_{0..1}(k_{\text{smooth}} \cdot \Delta t)\right)$$
3. **Xoay thân nhân vật theo tốc độ góc giới hạn (`ComputeNextRotation`):** Thay vì gán cứng góc xoay làm nhân vật giật mặt tức thời, hàm `ComputeNextRotation` xoay `transform.rotation` tiến dần về hướng di chuyển phẳng $\mathbf{d}_{\text{next}}$ bằng `Quaternion.RotateTowards` với tốc độ góc tối đa $\omega_{\text{turn}} = 540^\circ/\text{s}$ (`turnSpeed`).
4. **Dịch chuyển vật lý và đồng bộ ngược vị trí (`controller.Move`):** Vận tốc phẳng được tính bằng $\mathbf{v}_{XZ} = \mathbf{d}_{\text{next}} \cdot (v_{\text{base}} \cdot m_{\text{speed}})$ (trong đó $v_{\text{base}}$ lấy từ `CharacterStats` và $m_{\text{speed}}$ là hệ số nhân từ kỹ năng `SpeedBoost`), cộng với vector trọng lực `Physics.gravity` rồi đưa vào `CharacterController.Move()`. Ngay sau khi `CharacterController` giải quyết xong va chạm với tường và mặt đất, vị trí thực tế mới của nhân vật được đồng bộ ngược về lại cho `NavMeshAgent` qua lệnh `agent.nextPosition = transform.position`.

*Bảng 3.4. Đối chiếu hai chế độ hoạt động của cơ chế di chuyển lai (`CharacterMovement`)*

| Tiêu chí | Chế độ `Mode.Direction` | Chế độ `Mode.Agent` |
| :--- | :--- | :--- |
| **Bộ não kích hoạt** | `PlayerBrain` (hoặc khi nhân vật gọi `Stop()`) | `AIBrain` (`ChaserAIBrain`, `RunnerAIBrain`, `ChaserFsmBrain`, `RunnerFsmBrain`) |
| **Phương thức gọi** | `SetMoveDirection(Vector3 direction)` | `MoveTo(Vector3 destination)` |
| **Nguồn sinh vector hướng** | Trực tiếp từ vector hướng Joystick đã chiếu theo góc nhìn Camera | Từ `NavMeshAgent.desiredVelocity` sau khi tìm đường $A^*$ trên `NavMesh` |
| **Cơ chế tối ưu / chống rung** | Chuẩn hóa độ dài vector $\le 1$ trên mặt phẳng $XZ$ | Lọc ngưỡng đặt lại đích $0,15\text{m}$ + kiểm tra dừng `ShouldStopAtDestination` ($0,3\text{m}$) |
| **Đường ống vật lý dùng chung** | Nội suy hướng `SmoothDirection` (`Slerp`, rate 16) $\rightarrow$ Xoay thân `ComputeNextRotation` ($540^\circ/\text{s}$) $\rightarrow$ Dịch chuyển `CharacterController.Move` + Trọng lực $\rightarrow$ Đồng bộ `agent.nextPosition` |

#### 3.1.5. Điều khiển người chơi (PlayerBrain) và Camera Orbit 3D chống xuyên tường
Để mang lại trải nghiệm điều khiển góc nhìn thứ ba chuẩn mực trên cả màn hình cảm ứng di động lẫn máy tính, hệ thống điều khiển người chơi được phối hợp bởi ba lớp (Hình 3.3):
1. **Thu nhận thao tác vuốt đa điểm độc lập (`CameraLookTouchPad`):** Triển khai các giao diện sự kiện con trỏ của Unity UI (`IPointerDownHandler`, `IDragHandler`, `IPointerUpHandler`, `IPointerCancelHandler`). Lớp này khóa chặt theo mã định danh ngón tay `activePointerId`, giúp người chơi vừa giữ ngón tay trái trên cần gạt `UltimateJoystick` để chạy, vừa dùng ngón tay phải vuốt trên vùng `CamInput` để xoay camera mà hai luồng tín hiệu hoàn toàn không gây nhiễu nhau. Độ dịch chuyển pixel $\Delta \mathbf{p}$ được chuẩn hóa theo mật độ điểm ảnh thực tế của màn hình (`Screen.dpi`) so với mốc chuẩn $\text{DPI}_{\text{ref}} = 160$:
   $$\Delta \mathbf{p}_{\text{scaled}} = \Delta \mathbf{p} \times \frac{160}{\text{Screen.dpi}} \times \text{sensitivity}$$
2. **Camera quỹ đạo cầu 3D và chống xuyên tường (`SimpleFollowCamera`):** Trong `LateUpdate()`, camera tiêu thụ lượng dịch chuyển góc từ `CameraLookTouchPad` để cập nhật góc xoay ngang $\psi$ (`yaw`, tự do $360^\circ$) và góc ngẩng/cúi $\theta$ (`pitch`, kẹp trong khoảng $[-10^\circ, +65^\circ]$). Tọa độ lệch của camera trên mặt cầu bán kính $R_{\text{orbit}}$ quanh điểm nhìn của nhân vật được tính bằng `Quaternion.Euler(pitch, yaw, 0f) * new Vector3(0, 0, -distance)`. Để camera không bị xuyên qua tường hoặc cây cối khi người chơi đứng sát vách, hệ thống bắn một khối cầu `Physics.SphereCast` (bán kính `collisionRadius = 0,25m`) từ tâm nhìn nhân vật về phía vị trí camera lý tưởng; nếu chạm vật cản ở khoảng cách $d_{\text{hit}}$, khoảng cách camera được rút ngắn ngay về $\max(d_{\text{hit}} - 0,15\text{m}, d_{\text{min}})$.
3. **Chiếu vector di chuyển theo hướng nhìn Camera (`PlayerBrain.ToCameraRelativeMove`):** Khi người chơi đẩy cần gạt 2D $\mathbf{a} = (a_x, a_y)$, `PlayerBrain` lấy hai vector trục của camera là `cam.forward` và `cam.right`, triệt tiêu thành phần trục đứng $Y = 0$ rồi chuẩn hóa trên mặt phẳng ngang $XZ$ ($\mathbf{f}_{XZ}, \mathbf{r}_{XZ}$) để tổ hợp thành hướng di chuyển thực tế trong thế giới 3D:
   $$\mathbf{d}_{\text{move}} = a_x \cdot \mathbf{r}_{XZ} + a_y \cdot \mathbf{f}_{XZ}$$
   Nhờ phép chiếu này, thao tác đẩy cần gạt lên phía trên màn hình luôn giúp nhân vật chạy thẳng về hướng mà camera đang nhìn tới.

```mermaid
sequenceDiagram
    participant User as Người chơi (Đa điểm)
    participant Pad as CameraLookTouchPad
    participant Cam as SimpleFollowCamera
    participant Joy as InputSystemService / Joystick
    participant Brain as PlayerBrain
    participant Body as Character (Body)

    User->>Pad: Ngón phải vuốt vùng CamInput (OnDrag)
    Pad->>Pad: Khóa activePointerId & Chuẩn hóa theo Screen.dpi (160 DPI)
    Cam->>Pad: ConsumeLookDelta() trong LateUpdate()
    Cam->>Cam: StepOrbitAngles(yaw, pitch ∈ [-10°, 65°])
    Cam->>Cam: Physics.SphereCast kéo gần camera nếu vướng tường
    User->>Joy: Ngón trái đẩy Joystick (MoveAxis)
    Brain->>Joy: Đọc MoveAxis (ax, ay)
    Brain->>Cam: Đọc cameraTransform.forward & right
    Brain->>Brain: ToCameraRelativeMove(axis, cam) chiếu xuống mặt phẳng XZ
    Brain->>Body: Character.Move(worldMoveDirection)
```
*Hình 3.3. Lưu đồ chuỗi tương tác xoay Camera Orbit 3D đa điểm (`CameraLookTouchPad` $\rightarrow$ `SimpleFollowCamera`) và di chuyển tương đối theo hướng nhìn Camera (`PlayerBrain`)*

#### 3.1.6. Hệ thống Kỹ năng chiến thuật (Gun/EggProjectile, SpeedBoost, Decoy/DecoyLure)
Hệ thống kỹ năng được thiết kế theo hướng thành phần hóa (*Component-based Abilities*) thông qua giao diện `IAbility` (`Assets/Scripts/Abilities/IAbility.cs`), bộ quản lý danh sách kỹ năng theo thứ tự gắn trên Prefab `CharacterAbilities` và bộ đếm thời gian hồi chiêu thuần C# `CooldownTimer` (Bảng 3.5). `CooldownTimer` cung cấp các phương thức `IsReady(float now)`, `Remaining(float now)` và `NormalizedRemaining(float now)` (trả về tỉ lệ $[0, 1]$ để cập nhật trực tiếp vòng tròn hồi chiêu `Image.fillAmount` trên HUD).

*Bảng 3.5. Đặc tả thông số kỹ thuật của 3 kỹ năng chiến thuật trong ChaseGame*

| Kỹ năng (Lớp cài đặt) | Phe sở hữu & Slot | Tham số cấu hình chuẩn | Cơ chế hoạt động cốt lõi |
| :--- | :--- | :--- | :--- |
| **Súng bắn trứng**<br>(`Gun` & `EggProjectile`) | `Team.Chaser`<br>Slot 0 (`idx = 0`) | `range = 6,0m`<br>`cooldown = 2,8s`<br>`projectileSpeed = 14,5 m/s`<br>`projectileRadius = 0,14m`<br>`eyeHeight = 0,6m` | Sinh đạn trứng `EggProjectile` tại nòng súng; mỗi frame đạn bay và quét `Physics.SphereCastAll` dọc đoạn đường đi. Trúng Runner tự do $\rightarrow$ gọi `ICaptureService.Capture()`; trúng phân thân `DecoyLure` $\rightarrow$ gọi `decoy.Dismiss()`; trúng tường hoặc bay đủ $6\text{m}$ $\rightarrow$ tự hủy. |
| **Tăng tốc chạy**<br>(`SpeedBoost`) | - `Team.Runner`: Slot 0<br>- `Team.Chaser`: Slot 1 | - **Runner:** `1,65x`, `3,0s`, hồi `5,5s`<br>- **Chaser:** `1,45x`, `2,5s`, hồi `8,0s` | Gọi `CharacterMovement.SetSpeedMultiplier(multiplier)` để tăng đồng thời vận tốc `CharacterController` và `NavMeshAgent.speed` trong thời gian hiệu lực, sau đó tự động trả về $1,0\times$ khi hết hiệu lực hoặc khi `OnDisable`. |
| **Phân thân mồi nhử**<br>(`Decoy` & `DecoyLure`) | `Team.Runner`<br>Slot 1 (`idx = 1`) | `cooldown = 7,0s`<br>`lifetime = 4,0s`<br>`fleeAngleBias = ±55°` | Nhân bản (`Instantiate`) chính GameObject của Runner tại chỗ; lọc sạch `PlayerBrain` và khóa mọi kỹ năng trên bản sao; bỏ qua va chạm vật lý với bản gốc; gắn bộ não AI ở chế độ `IsClone = true` tự chạy trốn lệch góc $\pm 55^\circ$ để đánh lạc hướng Chaser trong $4\text{s}$. |

##### a) Kỹ năng Bắn đạn trứng (`Gun` và `EggProjectile`)
Khi Chaser (người chơi hoặc AI) kích hoạt kỹ năng ở `index = 0` với vector hướng ngắm $\mathbf{d}_{\text{aim}}$, lớp `Gun` kiểm tra hồi chiêu rồi khởi tạo một thực thể đạn trứng `EggProjectile` tại cao độ $h_{\text{eye}} = 0,6\text{m}$, dịch về phía trước thân nhân vật một khoảng `muzzleForwardOffset = 0,6m` (Hình 3.4).
- Vì đạn trứng bay với vận tốc cao ($v_{\text{egg}} = 14,5\text{ m/s}$), nếu chỉ dùng va chạm điểm tại vị trí mới ở mỗi khung hình, viên đạn có thể nhảy xuyên qua thân Runner giữa hai frame (*tunneling effect*). Để khắc phục triệt để, phương thức `EggProjectile.Step(float deltaTime)` tính quãng đường bước nhảy $\Delta s = \min(v_{\text{egg}} \cdot \Delta t, R_{\text{max}} - s_{\text{traveled}})$ rồi dùng `Physics.SphereCastAll` (bán kính $0,14\text{m}$) quét dọc toàn bộ đoạn thẳng từ vị trí cũ tới vị trí mới, sắp xếp các điểm va chạm theo khoảng cách tăng dần:
  - Bỏ qua mọi collider thuộc về bản thân người bắn hoặc đồng đội cùng phe `Team.Chaser`.
  - Nếu chạm phải một phân thân mồi nhử (`DecoyLure`): gọi `decoy.Dismiss()` để xóa phân thân ngay lập tức và hủy viên đạn (Chaser bị mất lượt bắn và chịu hồi chiêu $2,8\text{s}$ nhưng không bắt được người thật).
  - Nếu chạm phải một `Character` thuộc phe `Team.Runner` đang ở trạng thái `CaptureState.Free` (được kiểm tra qua hàm tĩnh `Gun.IsCapturable`): gọi `capture.Capture(target)` để nhốt Runner vào lồng và hủy viên đạn.
  - Nếu chạm vào tường/chướng ngại vật bản đồ hoặc tổng quãng đường bay `TraveledDistance` chạm ngưỡng `MaxRange` ($6,0\text{m}$): viên đạn tự hủy.

```mermaid
flowchart LR
    GUN["Gun.Use(self, aim)<br/>(Cooldown = 2,8s)"] -->|"Instantiate tại Muzzle<br/>(cao 0,6m, tiến 0,6m)"| EGG["EggProjectile<br/>(Speed = 14,5 m/s, Range = 6m)"]
    EGG -->|"Mỗi frame: Step(dt)"| SWEEP["Physics.SphereCastAll<br/>(Radius = 0,14m dọc bước nhảy)"]

    SWEEP -- "1. Trúng Runner tự do" --> CAP["JailService.Capture(target)<br/>Dựng lồng Cage & Hủy trứng"]
    SWEEP -- "2. Trúng Phân thân (DecoyLure)" --> DIS["DecoyLure.Dismiss()<br/>Xóa phân thân & Hủy trứng"]
    SWEEP -- "3. Trúng tường / Đạt 6m" --> DES["Destroy(gameObject)"]

    style EGG fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style CAP fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style DIS fill:#ffe0b2,stroke:#ef6c00,stroke-width:2px,color:#000
```
*Hình 3.4. Lưu đồ cơ chế kỹ năng Bắn đạn trứng (`Gun` $\rightarrow$ `EggProjectile` quét `SphereCastAll` $\rightarrow$ `JailService` dựng lồng giam `Cage`)*

##### b) Kỹ năng Phân thân mồi nhử AI độc lập (`Decoy` và `DecoyLure`)
Khác với cách làm đơn giản là đặt một cột mốc tĩnh, kỹ năng `Decoy` (`Assets/Scripts/Abilities/Decoy.cs`) tạo ra một **tác tử AI phân thân hoàn chỉnh** có ngoại hình, hoạt ảnh bước chạy và khả năng tìm đường `NavMesh` giống hệt 100% nhân vật Runner gốc để đánh lừa cả người chơi Chaser lẫn NPC Chaser (Hình 3.5):
1. **Nhân bản và làm sạch Component (`SanitizeCloneComponents`):** Khi Runner bấm nút kỹ năng 1, hệ thống gọi `Instantiate(self.gameObject, pos, rot)`. Ngay lập tức, hàm làm sạch gỡ bỏ `PlayerBrain` (nếu người dùng kỹ năng là Player), tắt toàn bộ các component `SpeedBoost`, `Decoy`, `CharacterAbilities`, đặt lại hệ số tốc độ về $1,0\times$ và không đăng ký bản sao này vào `ITeamRoster` (để phân thân không làm sai lệch số lượng Runner tự do hay điều kiện thắng/thua của trận đấu).
2. **Chống kẹt vật lý tại điểm sinh (`IgnoreCollisionBetween`):** Vì phân thân sinh ra đúng tại tọa độ của Runner gốc, hai bộ collider chồng khít lên nhau sẽ đẩy bật nhau ra nếu không xử lý. Hệ thống duyệt qua toàn bộ `Collider` của bản gốc và bản sao để gọi `Physics.IgnoreCollision(a, b, true)`.
3. **Kích hoạt bộ não AI chế độ Phân thân (`IRunnerCloneBrain.ConfigureAsClone`):** Hệ thống giữ lại (hoặc gắn mới qua `BrainFactory` đúng theo loại bộ não `BrainKind` mà đội Runner đang sử dụng — BT hoặc FSM) một bộ não AI cho phân thân, khởi tạo `Blackboard` riêng và gọi `ConfigureAsClone(initialDir, ±55°)`. Cờ `Blackboard.IsClone = true` được bật lên cùng góc lệch ngang `CloneFleeAngleBias = ±55°`: phân thân lập tức chọn một điểm chạy trốn trên `NavMesh` tách góc $55^\circ$ so với hướng chạy của Runner thật, đồng thời bị cấm dùng kỹ năng và cấm tìm chỗ ẩn nấp (`CanHide` luôn trả về `false` khi `IsClone == true` vì nhiệm vụ của mồi nhử là phải chạy lộ diện để thu hút hỏa lực của Chaser).
4. **Thu hút cảm biến và tự hủy (`DecoyLure`):** Bản sao được gắn component `DecoyLure` (tự đăng ký vào danh sách tĩnh `DecoyLure.Active`). Khi cảm biến `Sensor` của Chaser quét tìm mục tiêu, `Sensor.CandidatesFor(Team.Chaser)` gom cả các Runner tự do lẫn toàn bộ `DecoyLure.Active` vào chung danh sách ứng viên, khiến Chaser ưu tiên đuổi và bắn phân thân nếu phân thân chạy gần Chaser hơn. Phân thân tự hủy sau `lifetime = 4,0s` hoặc ngay khi trúng một viên đạn trứng.

```mermaid
flowchart TB
    USE["Runner kích hoạt Decoy.Use(self, aim)<br/>(Cooldown = 7,0s)"]
    CLONE["Instantiate(self.gameObject) ngay tại vị trí Runner"]
    CLEAN["SanitizeCloneComponents:<br/>- Gỡ PlayerBrain, khóa toàn bộ kỹ năng, không đưa vào TeamRoster<br/>- Physics.IgnoreCollision(Collider gốc, Collider phân thân)<br/>- Gắn DecoyLure(lifetime = 4,0s) vào DecoyLure.Active"]
    BRAIN["Gắn/Giữ IRunnerCloneBrain (RunnerAIBrain hoặc RunnerFsmBrain)<br/>ConfigureAsClone(initialDir, angleBias = ±55°):<br/>- Đặt Blackboard.IsClone = true<br/>- Tách hướng chạy ±55° khỏi Runner thật & Không tìm chỗ nấp"]
    END_COND{"Kết thúc vòng đời"}
    DISMISS["DecoyLure.Dismiss() → Xóa khỏi Active & Destroy"]

    USE --> CLONE --> CLEAN --> BRAIN --> END_COND
    END_COND -- "Hết 4,0 giây" --> DISMISS
    END_COND -- "Trúng đạn EggProjectile" --> DISMISS

    style CLONE fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style BRAIN fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style DISMISS fill:#ffcdd2,stroke:#c62828,stroke-width:2px,color:#000
```
*Hình 3.5. Lưu đồ cơ chế kỹ năng Phân thân mồi nhử AI độc lập (`Decoy` nhân bản runtime, lọc component và tách hướng chạy $\pm 55^\circ$)*

#### 3.1.7. Hệ thống Bắt giam (JailService) và Lồng giam vật lý tại chỗ (Cage)
Khi một Runner tự do bị trúng đạn trứng của Chaser, dịch vụ `JailService` (hiện thực giao diện `ICaptureService`) thực thi quy trình bắt giam một chiều:
1. Kiểm tra an toàn: Bỏ qua nếu đối tượng là `null`, thuộc phe `Team.Chaser`, là phân thân `DecoyLure`, hoặc đã ở trạng thái `CaptureState.Jailed` (đảm bảo một Runner bị hai viên đạn trúng cùng lúc không bao giờ sinh ra hai chiếc lồng chồng lên nhau).
2. Khóa trạng thái nhân vật: Đặt `runner.CaptureState = CaptureState.Jailed` (tự động kích hoạt `movement.Stop()`, khóa mọi lệnh qua Command Gating và bật tham số `IsJailed = true` trên `Animator`).
3. Chiếu tọa độ xuống `NavMesh` và dựng lồng giam vật lý `Cage`: Tìm điểm hợp lệ gần nhất trên `NavMesh` trong bán kính $2,0\text{m}$ từ vị trí Runner bị bắt, dịch chuyển Runner vào đúng tâm điểm đó và khởi tạo đối tượng lồng giam `Cage`.
4. Cấu tạo vật lý của `Cage`: Mỗi chiếc lồng có một `BoxCollider` kích thước $1,6 \times 2,0 \times 1,6\text{m}$ để chặn các nhân vật khác đi xuyên qua, nhưng gọi `Physics.IgnoreCollision` với toàn bộ collider của chính người bị nhốt bên trong để không đẩy bật người bị nhốt. Đồng thời, lồng được gắn thành phần `NavMeshObstacle` với `carving = false` (chế độ *avoidance*): các NPC đang chạy trên bản đồ sẽ tự động nhận diện lồng là vật cản cục bộ và lách qua mượt mà mà không làm thay đổi cấu trúc đa giác của dữ liệu `Game_Map_NavMesh.asset` đã bake.
5. Ghi nhận lồng mới vào danh sách `ActiveCages` và phát sự kiện `OnRunnerCaught(runner)`.

#### 3.1.8. Vòng đời trận đấu, giai đoạn chạy trước (Head-Start) và Luật thắng/thua
Vòng đời của một trận đấu được điều phối bởi `MatchController` kết hợp cùng hai lớp logic thuần không phụ thuộc `MonoBehaviour` là `MatchEvaluator` và `MatchClock` (Hình 3.6, Bảng 3.6).

```mermaid
sequenceDiagram
    participant SM as SpawnManager
    participant MC as MatchController
    participant RV as RoleRevealView
    participant Char as Characters (4 Chaser, 4 Runner)
    participant HUD as MatchHudView & MatchEndView

    SM->>Char: Spawn 4v4 & Gán ngẫu nhiên 1 Player + 7 NPC AI
    MC->>Char: Khóa toàn bộ 8 nhân vật (IsActionLocked = true)
    MC->>RV: Hiển thị lật thẻ công bố vai trò (RoleReveal = 4,0s)
    Note over MC,Char: Chuyển sang MatchPhase.HeadStart (10,0s)
    MC->>Char: Mở khóa 4 Runner (IsActionLocked = false)<br/>Giữ khóa 4 Chaser (IsActionLocked = true)
    MC->>HUD: Hiện Banner nhiệm vụ theo vai trò + Đồng hồ chạy trước 10s
    loop 3 giây cuối của HeadStart (3s → 1s)
        MC->>HUD: Hiện chữ đếm ngược lớn giữa màn hình: "3" → "2" → "1" (DOTween Pop)
    end
    Note over MC,Char: Hết 10s → Chuyển sang MatchPhase.Playing (90,0s)
    MC->>Char: Mở khóa đồng loạt 4 Chaser (IsActionLocked = false)
    MC->>HUD: Hiện chữ lớn "READY!" (0,85s) & Bắt đầu đếm ngược 90s trận chính
    loop Mỗi khung hình Tick() trong MatchPhase.Playing
        MC->>MC: MatchEvaluator.Evaluate(freeRunners, totalRunners, RemainingSeconds)
    end
    Note over MC,HUD: Khi ChasersWin hoặc RunnersWin → MatchPhase.Ended
    MC->>HUD: Time.timeScale = 0 & Hiển thị MatchEndView (BẠN THẮNG / BẠN THUA)
```
*Hình 3.6. Biểu đồ tuần tự vòng đời trận đấu: Mở thẻ vai trò (`RoleReveal`) $\rightarrow$ Chạy trước 10 giây khóa Chaser (`HeadStart`) $\rightarrow$ Trận chính 90 giây (`Playing`) $\rightarrow$ Kết thúc (`Ended`)*

*Bảng 3.6. Các giai đoạn trong vòng đời trận đấu (`MatchPhase`) và cơ chế khóa hành động*

| Giai đoạn | Thời lượng cấu hình | Trạng thái Phe Runner | Trạng thái Phe Chaser | Hiển thị trên Giao diện HUD |
| :--- | :---: | :--- | :--- | :--- |
| **1. Mở thẻ vai trò**<br>(`RoleReveal` trong `HeadStart`) | $4,0\text{s}$ (`roleRevealDuration`)<br>*(Bằng $0\text{s}$ khi chạy Benchmark)* | Bị khóa đứng yên (`IsActionLocked = true`) | Bị khóa đứng yên (`IsActionLocked = true`) | Phủ màn hình bằng bảng `RoleRevealView`, chạy hiệu ứng lật thẻ 3D công bố người chơi thuộc phe Gà hay phe Người. |
| **2. Chạy trước**<br>(`MatchPhase.HeadStart`) | $10,0\text{s}$ (`headStartDuration`) | **Được mở khóa** (`IsActionLocked = false`), tự do chạy trốn & dùng kỹ năng | **Bị khóa hành động** (`IsActionLocked = true`), nhưng Player Chaser vẫn xoay được Camera $360^\circ$ | Banner hướng dẫn nhiệm vụ ở đỉnh màn hình; 3 giây cuối hiện số đếm ngược lớn `3` (Vàng) $\rightarrow$ `2` (Cam) $\rightarrow$ `1` (Đỏ) ở chính giữa màn hình. |
| **3. Trận đấu chính**<br>(`MatchPhase.Playing`) | $90,0\text{s}$ (`matchDuration`) | Tự do di chuyển, ẩn nấp và dùng kỹ năng (trừ những Runner đã bị bắt vào lồng) | **Được mở khóa đồng loạt** (`IsActionLocked = false`), bắt đầu truy đuổi và bắn trứng | Hiện chữ lớn `READY!` (Xanh lá) trong $0,85\text{s}$ rồi tắt; đồng hồ chính đếm ngược từ `01:30`, cập nhật bộ đếm `Runner tự do / Tổng số`. |
| **4. Kết thúc trận**<br>(`MatchPhase.Ended`) | Cho tới khi bấm Chơi lại / Thoát | Đóng băng thời gian (`Time.timeScale = 0`) | Đóng băng thời gian (`Time.timeScale = 0`) | Hiện bảng `MatchEndView` với thông điệp `BẠN THẮNG` hoặc `BẠN THUA` quy chiếu theo phe của người chơi (`MatchEvaluator.ForPlayer`). |

Luật xét kết quả trận đấu được đóng gói trong phương thức tĩnh thuần `MatchEvaluator.Evaluate(int freeRunnerCount, int totalRunnerCount, float timeRemaining)`:
$$\text{MatchState} = \begin{cases} \text{Ongoing} & \text{nếu } \text{totalRunnerCount} \le 0 \text{ (chưa spawn xong)} \\ \text{ChasersWin} & \text{nếu } \text{freeRunnerCount} \le 0 \\ \text{RunnersWin} & \text{nếu } \text{freeRunnerCount} > 0 \land \text{timeRemaining} \le 0 \\ \text{Ongoing} & \text{nếu } \text{freeRunnerCount} > 0 \land \text{timeRemaining} > 0 \end{cases}$$

Việc kiểm tra `totalRunnerCount <= 0` ở nhánh đầu tiên ngăn chặn triệt để lỗi điều kiện tranh chấp (*race condition*) ở khung hình đầu tiên khi `MatchController.Tick()` chạy trước khi `SpawnManager` kịp thêm các Runner vào `TeamRoster`. Đồng thời, trước mọi thao tác nạp lại cảnh (`Replay`) hoặc quay về màn hình chính (`Quit`), hàm `PrepareSceneExit()` luôn đặt lại `Time.timeScale = 1f` và xóa danh sách tĩnh `DecoyLure.Active` để không rò rỉ trạng thái đóng băng sang trận đấu tiếp theo.

#### 3.1.9. Hệ thống khởi tạo trận đấu (SpawnManager, TeamRoster) và Hoạt ảnh (BlendTree)
- **Khởi tạo đội hình 4v4 (`SpawnManager`):** Khi bắt đầu cảnh `Game`, `SpawnManager.Start()` sử dụng hàm tĩnh `PickPlayerTeam(Random.value)` (tỉ lệ 50/50) để chọn phe cho người chơi. Sau đó, `SpawnTeam` duyệt qua 4 điểm xuất phát của phe Chaser (`ChaserSpawn_0..3`) và 4 điểm xuất phát của phe Runner (`RunnerSpawn_0..3`): nhân vật ở vị trí `slot 0` của phe người chơi được gắn `PlayerBrain` và gán vào `roster.PlayerCharacter`; 7 nhân vật còn lại được gắn bộ não AI thông qua `BrainFactory.AttachChaser` hoặc `BrainFactory.AttachRunner`. Ở chế độ mô phỏng tự động (*Benchmark Mode*), cờ `SpawnPlayerControlledCharacter` được đặt về `false` để cả 8 nhân vật đều được gắn bộ não AI.
- **Đồng bộ hoạt ảnh (`CharacterAnimationController`):** Lắng nghe vận tốc phẳng thực tế của `CharacterController`, chuẩn hóa theo tốc độ cơ bản rồi truyền vào tham số `Speed` của `Animator` BlendTree với thời gian làm mượt `speedDampTime = 0,1s`. Khi nhân vật kích hoạt kỹ năng, sự kiện `ICharacterAbilities.OnAbilityUsed(int index)` kích hoạt trigger `OnAbility` kèm `AbilityID`; khi nhân vật bị nhốt vào lồng, tham số `IsJailed` chuyển sang `true` để phát hoạt ảnh bị giam giữ.

#### 3.1.10. Hệ thống giao diện người dùng (Menu, Role Reveal, HUD, Aim Assist)
- **Giao diện HUD theo vai trò (`MatchHudView` & `AbilityButtonView`):** Ngay khi `MatchController` liên kết `PlayerCharacter` vào HUD, các nhóm nút kỹ năng tự động ẩn/hiện theo thuộc tính `RoleVisibility` (`ChaserOnly` hiển thị nút *Bắn trứng* và *Tăng tốc Chaser*; `RunnerOnly` hiển thị nút *Tăng tốc Runner* và *Phân thân Decoy*). Mỗi nút kỹ năng hiển thị trực quan lớp phủ quạt hồi chiêu $360^\circ$ (`CooldownFill`), số giây đếm ngược (`CooldownText` định dạng số thập phân `0.0` khi còn dưới $1\text{s}$) và viền sáng `ActiveBorder` khi kỹ năng đang phát huy hiệu lực.
- **Thuật toán hỗ trợ ngắm bắn cho người chơi Chaser (`AbilityButtonView.ComputeChaserAimDirection`):** Trên màn hình cảm ứng di động, việc vừa chạy vừa xoay thân nhân vật chính xác tuyệt đối vào một Runner đang di chuyển ở tốc độ $6\text{ m/s}$ là rất khó. Do đó, khi người chơi Chaser bấm nút *Bắn trứng* (`abilityIndex == 0`), hàm `ComputeChaserAimDirection` quét toàn bộ Runner tự do và phân thân `DecoyLure` trong bán kính hỗ trợ ngắm (`aimAssistRadius = 10m`) nằm trong hình nón phía trước mặt hướng nhìn camera/nhân vật, kiểm tra không bị tường chắn rồi tự động xoay hướng bắn $\mathbf{d}_{\text{aim}}$ về phía mục tiêu gần trục ngắm nhất.

Hình 3.7, Hình 3.8 và Hình 3.9 dưới đây minh họa trực quan môi trường bản đồ 3D đã nướng lưới điều hướng `NavMesh`, giao diện người dùng qua các giai đoạn đầu trận và các pha sử dụng kỹ năng thực tế trong *ChaseGame*.

![Hình 3.7. Hình chụp tổng quan bản đồ 3D của ChaseGame trong Unity Editor có bật lớp phủ lưới điều hướng NavMesh màu xanh dương](screenshots/fig3_7_map_navmesh_editor.png)
*Hình 3.7. Hình chụp tổng quan bản đồ 3D của ChaseGame trong Unity Editor có bật lớp phủ lưới điều hướng `NavMesh` màu xanh dương (tránh toàn bộ tường chắn và chướng ngại vật)*

![Hình 3.8. Hình chụp giao diện mở thẻ công bố vai trò đầu trận (RoleRevealView) và màn hình đếm ngược giai đoạn chạy trước 10 giây kèm giao diện điều khiển HUD (MatchHudView)](screenshots/fig3_8_role_reveal_and_hud.png)
*Hình 3.8. Hình chụp giao diện mở thẻ công bố vai trò đầu trận (`RoleRevealView`) và màn hình đếm ngược giai đoạn chạy trước 10 giây (`3 – 2 – 1 – READY!`) kèm giao diện điều khiển HUD (`MatchHudView`)*

![Hình 3.9. Hình chụp thực tế kỹ năng trong trận đấu: (a) Phe Chaser bắn đạn trứng EggProjectile nhốt Runner vào lồng giam vật lý Cage; (b) Phe Runner kích hoạt kỹ năng phân thân mồi nhử Decoy tách hướng chạy](screenshots/fig3_9_gameplay_egg_cage_decoy.png)
*Hình 3.9. Hình chụp thực tế kỹ năng trong trận đấu: (a) Phe Chaser bắn đạn trứng `EggProjectile` nhốt Runner vào lồng giam vật lý `Cage`; (b) Phe Runner kích hoạt kỹ năng phân thân mồi nhử `Decoy` tách hướng chạy $\pm 55^\circ$*

---

### 3.2. Xây dựng hệ thống AI NPC dựa trên Tick-based Behavior Tree và khung đối chứng FSM

Mục này hiện thực hóa toàn bộ các quyết định kiến trúc AI đã lựa chọn ở Phần 2: xây dựng lớp khung `AIBrain` vận hành ở tần số điều tiết $8\text{ Hz}$ lệch pha, cài đặt lõi **Tick-based / Polling Behavior Tree** thuần C#, bộ nhớ `Blackboard`, cảm biến `Sensor`, thư viện hành động dùng chung, hai cây hành vi `ChaserAIBrain` & `RunnerAIBrain`, cùng hai máy trạng thái đối chứng `ChaserFsmBrain` & `RunnerFsmBrain` (Hình 3.10).

```mermaid
classDiagram
    class CharacterBrain {
        <<abstract>>
        +Character Character
        +Initialize(Character)
    }

    class AIBrain {
        <<abstract>>
        +Blackboard Blackboard
        +BrainKind Kind*
        +DecisionStats Stats
        -Sensor sensor
        -float tickInterval
        -float accum
        +Initialize(Character, ITeamRoster, AIConfig)
        -Update()
        +TickForTests()
        #OnBuild()*
        #Decide(Blackboard)*
    }

    class BehaviourTreeBrain {
        <<abstract>>
        +Node Root
        +BrainKind Kind = BehaviourTree
        #BuildTree()* Node
        #OnBuild()
        #Decide(Blackboard)
    }

    class FsmBrain {
        <<abstract>>
        +StateMachine Machine
        +BrainKind Kind = Fsm
        #BuildMachine()* StateMachine
        #OnBuild()
        #Decide(Blackboard)
    }

    class ChaserAIBrain {
        #BuildTree() Node
        #Decide(Blackboard)
        -SearchBranch(Blackboard)$ NodeStatus
    }

    class RunnerAIBrain {
        +bool IsClone
        +ConfigureAsClone(Vector3, float)
        #BuildTree() Node
        -CanHide(Blackboard)$ bool
        -HideInCover(Blackboard)$ NodeStatus
    }

    class ChaserFsmBrain {
        #BuildMachine() StateMachine
    }

    class RunnerFsmBrain {
        +bool IsClone
        +ConfigureAsClone(Vector3, float)
        #BuildMachine() StateMachine
    }

    class Node {
        <<abstract>>
        +IReadOnlyList~Node~ Children
        +Tick(Blackboard)* NodeStatus
    }

    class Selector {
        -Node[] children
        +Tick(Blackboard) NodeStatus
    }

    class Sequence {
        -Node[] children
        +Tick(Blackboard) NodeStatus
    }

    class ConditionNode {
        -Func~Blackboard,bool~ predicate
        +Tick(Blackboard) NodeStatus
    }

    class ActionNode {
        -Func~Blackboard,NodeStatus~ action
        +Tick(Blackboard) NodeStatus
    }

    CharacterBrain <|-- AIBrain
    AIBrain <|-- BehaviourTreeBrain
    AIBrain <|-- FsmBrain
    BehaviourTreeBrain <|-- ChaserAIBrain
    BehaviourTreeBrain <|-- RunnerAIBrain
    FsmBrain <|-- ChaserFsmBrain
    FsmBrain <|-- RunnerFsmBrain
    BehaviourTreeBrain --> Node : sở hữu Root
    Node <|-- Selector
    Node <|-- Sequence
    Node <|-- ConditionNode
    Node <|-- ActionNode
```
*Hình 3.10. Sơ đồ lớp (Class Diagram) của phân hệ AI: `AIBrain`, `BehaviourTreeBrain`, `FsmBrain`, và gói `ChaseGame.AI.BehaviourTree`*

#### 3.2.1. Kiến trúc khung điều khiển AIBrain và cơ chế Throttled Tick (8 Hz) lệch pha ngẫu nhiên
Để đảm bảo cuộc so sánh giữa Behavior Tree và FSM hoàn toàn công bằng, lớp trừu tượng `AIBrain` (`Assets/Scripts/AI/AIBrain.cs`) được thiết kế làm "vật chủ" (*Host*) dùng chung cho mọi kiến trúc ra quyết định. `AIBrain` sở hữu `Blackboard`, tham chiếu tới `Sensor`, bộ thống kê `DecisionStats` và điều phối vòng lặp thời gian trong `Update()`:

```csharp
tickInterval = config != null && config.TickRateHz > 0f ? 1f / config.TickRateHz : 0.2f;
accum = Random.Range(0f, tickInterval);
```
Trong `Update()` mỗi khung hình, `AIBrain` thực hiện 4 bước kiểm soát nghiêm ngặt:
1. Kiểm tra cờ khởi tạo `built` và điều kiện `Character.CanAct`: nếu nhân vật đang bị khóa trong giai đoạn `HeadStart` hoặc đã bị nhốt vào lồng (`Jailed`), lập tức thoát ra mà không chạy cảm biến hay duyệt cây.
2. Cộng dồn thời gian `accum += Time.deltaTime`. Nếu `accum < tickInterval` ($\Delta t = 1 / 8 = 0,125\text{s}$), thoát ngay lập tức (nhân vật vẫn tiếp tục di chuyển mượt trên đường đi hiện tại nhờ `CharacterMovement.Update()` chạy độc lập ở mọi frame).
3. Khi `accum >= tickInterval`, đặt lại `accum = 0f`, bấm đồng hồ `Stopwatch` đo thời gian thực thi `sensor.Sense(Blackboard)` (`senseMs`).
4. Cập nhật mốc thời gian `Blackboard.Now = Time.time`, ghi nhận hành vi trước khi quyết định (`before = Blackboard.ActiveBehaviour`), bấm đồng hồ `Stopwatch` đo thời gian thực thi hàm trừu tượng `Decide(Blackboard)` (`decideMs`), rồi ghi vào `Stats.Record(senseMs, decideMs, before, Blackboard.ActiveBehaviour)`.

Nhờ khởi tạo `accum = Random.Range(0f, tickInterval)` khi spawn, thời điểm suy nghĩ của 7–8 NPC được rải đều trên trục thời gian, triệt tiêu hoàn toàn hiện tượng cả 8 NPC cùng bắn `Raycast` và duyệt cây trong cùng một frame. Ngoài ra, `AIBrain` cung cấp phương thức `TickForTests()` gọi trực tiếp `Decide(Blackboard)` (bỏ qua bộ đếm thời gian và `Sensor`) để các bài Unit Test trong EditMode có thể kiểm thử trực tiếp cấu trúc quyết định với một `Blackboard` dựng sẵn.

#### 3.2.2. Cài đặt lõi Tick-based / Polling Behavior Tree Engine thuần C#
Gói `ChaseGame.AI.BehaviourTree` (`Assets/Scripts/AI/BehaviourTree/`) cài đặt mô hình **Tick-based / Polling BT** kết hợp **Priority / Deterministic Logic** và **Stateless Delegate Nodes** qua 6 tệp mã nguồn thuần C# (không phụ thuộc `MonoBehaviour`, Bảng 3.7):

*Bảng 3.7. Các lớp cốt lõi trong gói `ChaseGame.AI.BehaviourTree`*

| Lớp / Kiểu | Loại nút | Cài đặt phương thức `Tick(Blackboard bb)` & Đặc điểm |
| :--- | :--- | :--- |
| `NodeStatus` | Enum | Ba trạng thái kết quả chuẩn: `Success`, `Failure`, `Running`. |
| `Node` | Lớp cơ sở trừu tượng | Khai báo `abstract NodeStatus Tick(Blackboard bb)` và thuộc tính `virtual IReadOnlyList<Node> Children` (mặc định mảng rỗng `Array.Empty<Node>()`) để công cụ phân tích tĩnh có thể đếm tự động kích thước cây. |
| `Selector` | Composite (OR ưu tiên) | Nhận mảng `params Node[] children`. Duyệt `foreach (var child in children)`: gọi `status = child.Tick(bb)`; nếu `status != NodeStatus.Failure` thì **ngắt mạch ngay lập tức** và trả về `status` (`Success` hoặc `Running`). Chỉ trả về `Failure` khi mọi nhánh con đều thất bại. |
| `Sequence` | Composite (AND tuần tự) | Nhận mảng `params Node[] children`. Duyệt `foreach (var child in children)`: gọi `status = child.Tick(bb)`; nếu `status != NodeStatus.Success` thì **ngắt mạch ngay lập tức** và trả về `status` (`Failure` hoặc `Running`). Chỉ trả về `Success` khi mọi nhánh con đều thành công. |
| `ConditionNode` | Leaf (Nút lá điều kiện) | Giữ hàm ủy quyền `readonly Func<Blackboard, bool> predicate`. Khi `Tick(bb)`: trả về `predicate(bb) ? NodeStatus.Success : NodeStatus.Failure`. |
| `ActionNode` | Leaf (Nút lá hành động) | Giữ hàm ủy quyền `readonly Func<Blackboard, NodeStatus> action`. Khi `Tick(bb)`: gọi và trả về trực tiếp `action(bb)`. |
| `BehaviourTreeStats` | Tiện ích phân tích tĩnh | Phương thức đệ quy `CountNodes(Node root)` duyệt qua thuộc tính `Children` để đếm tổng số nút của bất kỳ cây hành vi nào phục vụ kiểm thử và báo cáo số liệu tĩnh. |

Lớp cơ sở `BehaviourTreeBrain` kế thừa `AIBrain` chỉ cần cài đặt đúng hai phương thức cực kỳ súc tích:
```csharp
protected override void OnBuild() => Root = BuildTree();
protected override void Decide(Blackboard bb) => Root.Tick(bb);
```
Đúng như nguyên lý **Tick-based / Polling BT**, ở mỗi nhịp `Decide(bb)`, `Root.Tick(bb)` luôn bắt đầu đánh giá lại từ nút gốc xuống các nhánh lá mà không lưu giữ con trỏ nút đang chạy trên cây.

#### 3.2.3. Thiết kế bộ nhớ Blackboard và cấu hình tham số AIConfig
Vì các nút của cây hành vi hoàn toàn phi trạng thái (*Stateless*), lớp `Blackboard` (`Assets/Scripts/AI/BehaviourTree/Blackboard.cs`) được thiết kế làm kho lưu trữ ngữ cảnh tập trung cho từng NPC, bao gồm 3 nhóm trường dữ liệu (Bảng 3.8):
1. **Nhóm tham chiếu hệ thống & cảm biến:** `Self`, `Roster`, `Config`, `Now`, `SightMask`, `EyeHeight`, `ActiveBehaviour`.
2. **Nhóm dữ liệu nhận thức và điều hướng dùng chung cho cả BT và FSM:** `CurrentTarget` (mục tiêu Chaser đang khóa), `NearestThreat` (Chaser gần nhất đang đe dọa Runner), `Destination` (tọa độ đích đi tuần hoặc vị trí nhìn thấy mục tiêu lần cuối), `IsFleeing` (cờ nhớ hysteresis chạy trốn), `IsClone` và `CloneFleeAngleBias` (cấu hình phân thân).
3. **Nhóm 5 trường bộ nhớ trạng thái dành riêng cho Behavior Tree:** Do cây hành vi duyệt lại từ gốc mỗi tick và một `ConditionNode` không thể truyền trực tiếp biến cục bộ sang `ActionNode` đứng sau nó, `Blackboard` lưu trữ 5 trường phục vụ riêng cho hai hành vi mở rộng của BT là `ChaserHadTarget`, `SearchStartedAt`, `SearchPoints`, `SearchIndex` (cho nhánh lùng sục của Chaser BT) và `CoverPoint` (tọa độ chỗ nấp mà `ConditionNode(CanHide)` tìm thấy để chuyển giao cho `ActionNode(HideInCover)` trong cùng một nhịp tick của Runner BT).

*Bảng 3.8. Cấu trúc các trường dữ liệu nhận thức và trạng thái nhớ trên `Blackboard`*

| Tên trường | Kiểu dữ liệu | Phạm vi sử dụng | Ý nghĩa và vai trò trong quá trình ra quyết định |
| :--- | :--- | :---: | :--- |
| `Self`, `Roster`, `Config` | `Character`, `ITeamRoster`, `AIConfig` | Dùng chung | Tham chiếu tới thân xác bản thân, danh sách 2 đội và cấu hình tham số AI. |
| `CurrentTarget` | `Transform` | Chaser (BT & FSM) | Runner tự do (hoặc phân thân `DecoyLure`) gần nhất nhìn thấy được do `Sensor` cập nhật. |
| `NearestThreat` | `Transform` | Runner (BT & FSM) | Chaser gần nhất nhìn thấy được trong tầm nhìn do `Sensor` cập nhật. |
| `Destination` | `Vector3?` | Dùng chung | Điểm đích hiện hành trên `NavMesh` (dùng cho `Wander` hoặc lưu vị trí cuối cùng thấy mục tiêu). |
| `IsFleeing` | `bool` | Runner (BT & FSM) | Cờ nhớ trạng thái đang chạy trốn để áp dụng ngưỡng thoát trễ $1,35 \times R_{\text{threat}}$. |
| `IsClone`, `CloneFleeAngleBias` | `bool`, `float` | Runner (BT & FSM) | Đánh dấu nhân vật là phân thân `Decoy` và lưu góc lệch hướng chạy trốn ($\pm 50^\circ \sim 55^\circ$). |
| `Now`, `SightMask`, `EyeHeight` | `float`, `int`, `float` | Dùng chung | Thời gian thực của nhịp hiện tại và thông số mặt nạ vật cản/độ cao mắt đồng bộ từ `Sensor`. |
| `ActiveBehaviour` | `BehaviourId` | Dùng chung | Nhãn hành vi đang thực thi (`Wander`, `Chase`, `Shoot`, `Search`, `Flee`, `Hide`) để `DecisionStats` đếm tần suất chuyển trạng thái. |
| `ChaserHadTarget`, `SearchStartedAt`, `SearchPoints`, `SearchIndex` | `bool`, `float`, `List<Vector3>`, `int` | **Chỉ Chaser BT** | Bộ nhớ trạng thái lùng sục giữa các nhịp tick của `ChaserAIBrain` (trong FSM, các biến này nằm kín trong `SearchState`). |
| `CoverPoint` | `Vector3?` | **Chỉ Runner BT** | Tọa độ điểm nấp tìm được bởi `ConditionNode(CanHide)` chuyển sang `ActionNode(HideInCover)` trong cùng nhịp tick. |

Toàn bộ các hằng số điều chỉnh hành vi AI được gom vào `ScriptableObject` `AIConfig` (`Assets/Configs/AIConfig.asset`, Bảng 3.9).

*Bảng 3.9. Bộ tham số cấu hình AI trong `AIConfig.asset`*

| Tham số | Giá trị chuẩn | Đơn vị | Ý nghĩa điều khiển |
| :--- | :---: | :---: | :--- |
| `visionRadius` | $12,0$ | $\text{m}$ | Bán kính tầm nhìn phát hiện mục tiêu mới của cảm biến `Sensor` (giữ dấu tới $13,8\text{m}$). |
| `shootRange` | $6,0$ | $\text{m}$ | Khoảng cách phẳng tối đa để Chaser kích hoạt nhánh bắn đạn trứng `AimAndShoot`. |
| `threatRadius` | $9,0$ | $\text{m}$ | Bán kính đe dọa kích hoạt trạng thái ẩn nấp/chạy trốn của Runner (ngưỡng thoát $12,15\text{m}$). |
| `wanderRadius` | $6,0$ | $\text{m}$ | Bán kính lấy mẫu điểm đi tuần ngẫu nhiên trên `NavMesh`. |
| `tickRateHz` | $8,0$ | $\text{Hz}$ | Tần số quét cảm biến và duyệt cây hành vi ($\Delta t = 0,125\text{s}$ mỗi nhịp quyết định). |
| `searchDurationSeconds` | $6,0$ | $\text{s}$ | Thời gian tối đa Chaser lùng sục quanh vị trí mất dấu trước khi quay về đi tuần. |
| `searchPointCount` | $4$ | Điểm | Số điểm quét trên `NavMesh` sinh ra xung quanh vị trí nhìn thấy mục tiêu lần cuối. |
| `searchRadius` | $4,0$ | $\text{m}$ | Bán kính phân bố các điểm lùng sục quanh vị trí nhìn thấy mục tiêu lần cuối. |
| `coverSearchRadius` | $10,0$ | $\text{m}$ | Bán kính tối đa để Runner quét tìm điểm ẩn nấp khuất tầm nhìn Chaser. |
| `coverSampleCount` | $12$ | Hướng | Số tia góc phương vị lấy mẫu xung quanh Runner khi tìm điểm ẩn nấp. |

#### 3.2.4. Xây dựng cảm biến thị giác Sensor, kiểm tra LOS xuyên đồng đội và khóa mục tiêu Stickiness
Component `Sensor` (`Assets/Scripts/AI/Sensor.cs`) được `AIBrain` gọi ở đầu mỗi nhịp tick thông qua phương thức `Sense(Blackboard bb)`. Để đảm bảo khả năng kiểm thử đơn vị 100% trong EditMode mà không cần khởi tạo cảnh 3D hay gọi `Physics.Raycast` thật, toàn bộ logic lọc ứng viên và chấm điểm chọn mục tiêu trong `Sensor` được tách thành các phương thức tĩnh thuần khiết (`static pure functions`):
1. **Thu thập ứng viên (`Sensor.CandidatesFor`):**
   - Nếu `selfTeam == Team.Chaser`: Duyệt danh sách `roster.GetFreeRunners()` lấy tất cả Runner chưa bị bắt, sau đó duyệt tiếp danh sách tĩnh `DecoyLure.Active` để gom toàn bộ các phân thân mồi nhử đang hoạt động vào chung danh sách ứng viên `List<Candidate>`. Nhờ vậy, đối với mắt của một Chaser, phân thân mồi nhử hoàn toàn bình đẳng với Runner thật.
   - Nếu `selfTeam == Team.Runner`: Duyệt danh sách `roster.Chasers` lấy toàn bộ 4 Chaser làm ứng viên mối đe dọa.
2. **Chấm điểm chọn mục tiêu có độ bám dính (`Sensor.NearestVisible`):**
   - Nhận vào tọa độ người quan sát `from`, danh sách ứng viên, bán kính tầm nhìn cơ sở $R_{\text{vision}} = 12\text{m}$, hàm ủy quyền kiểm tra đường nhìn `Func<Vector3, Vector3, bool> hasLineOfSight` và tham chiếu mục tiêu đã chọn ở nhịp trước `currentSelection`.
   - Áp dụng đúng công thức toán học đã thiết kế ở mục 2.3.2: nới bán kính tối đa lên $1,15 \times R_{\text{vision}}$ cho `currentSelection`, kiểm tra `hasLineOfSight(from, candidate.Position)` và nhân hệ số thiên vị bình phương khoảng cách `StickinessSqrBias = 0.64f` cho mục tiêu đang khóa.
3. **Kiểm tra đường nhìn thẳng xuyên nhân vật (`Sensor.HasLineOfSight`):**
   - Nâng hai điểm đầu mút lên độ cao `eyeHeight = 0.6f`, dịch điểm xuất phát của tia về phía mục tiêu một khoảng `bodyClearance = 0.45f` để vượt ra ngoài vỏ collider của bản thân, rồi bắn `Physics.Raycast` với mặt nạ `obstacleMask`. Nếu vật thể chạm phải có gắn `Character` ở cấp cha (`GetComponentInParent<Character>() != null`), hàm trả về `true` (đồng đội hoặc nhân vật khác không làm chắn tầm nhìn); chỉ khi chạm vào tường/vật cản địa hình mới trả về `false`.

#### 3.2.5. Thiết kế thư viện hành động dùng chung (AIActions, ChaserActions, RunnerActions)
Trong thư mục `Assets/Scripts/AI/Actions/`, toàn bộ các phép tính hình học và lệnh điều khiển thân xác được gom vào 3 lớp tĩnh là `AIActions`, `ChaserActions` và `RunnerActions`. Cả bộ não Behavior Tree lẫn bộ não FSM đều gọi tới đúng các hàm tĩnh này, đảm bảo sự khác biệt duy nhất giữa hai kiến trúc chỉ nằm ở **cách chọn hàm nào được chạy**. Đồng thời, mỗi hàm hành động khi thực thi đều gán nhãn `bb.ActiveBehaviour` tương ứng (`Wander`, `Chase`, `Shoot`, `Search`, `Flee`, `Hide`) để bộ đo `DecisionStats` theo dõi chính xác mọi lần chuyển đổi hành vi.

#### 3.2.6. Thiết kế và cài đặt cây hành vi phe Đi săn (ChaserAIBrain)
Lớp `ChaserAIBrain` (`Assets/Scripts/AI/ChaserAIBrain.cs`) kế thừa `BehaviourTreeBrain`, xây dựng cây hành vi gồm **9 nút** chia làm **4 nhánh ưu tiên** dưới một nút gốc `Selector` duy nhất (Hình 3.11, Bảng 3.10):

```csharp
protected override Node BuildTree()
{
    return new Selector(
        new Sequence(
            new ConditionNode(ChaserActions.CanShoot),
            new ActionNode(ChaserActions.AimAndShoot)),
        new Sequence(
            new ConditionNode(ChaserActions.HasTarget),
            new ActionNode(ChaserActions.ChaseTarget)),
        new ActionNode(SearchBranch),
        new ActionNode(AIActions.Wander));
}
```

```mermaid
flowchart TB
    ROOT["<b>Selector (Root)</b><br/><i>Duyệt ưu tiên từ trái sang phải mỗi 0,125s</i>"]

    SEQ_SHOOT["<b>Sequence (Nhánh 1: Tấn công)</b>"]
    COND_SHOOT["<b>ConditionNode: CanShoot</b><br/>CurrentTarget ≠ null<br/>&& PlanarDist ≤ ShootRange (6m)<br/>&& Self.IsAbilityReady(0)"]
    ACT_SHOOT["<b>ActionNode: AimAndShoot</b><br/>- ActiveBehaviour = Shoot<br/>- Lưu bb.Destination = targetPos<br/>- MoveTo(targetPos)<br/>- UseAbility(0, dirToTarget) → Running"]

    SEQ_CHASE["<b>Sequence (Nhánh 2: Rượt đuổi)</b>"]
    COND_CHASE["<b>ConditionNode: HasTarget</b><br/>CurrentTarget ≠ null"]
    ACT_CHASE["<b>ActionNode: ChaseTarget</b><br/>- ActiveBehaviour = Chase<br/>- Lưu bb.Destination = targetPos<br/>- Nếu IsAbilityReady(1) → UseAbility(1) (SpeedBoost)<br/>- MoveTo(targetPos) → Running"]

    ACT_SEARCH["<b>ActionNode: SearchBranch (Nhánh 3: Lùng sục)</b><br/>- Nếu vừa mất dấu (ChaserHadTarget && Destination ≠ null):<br/>  Sinh 4 điểm quét quanh Destination (bán kính 4m), đi tới vị trí cuối<br/>- Trong vòng 6,0s: gọi SearchStep tuần tự qua 4 điểm → Running<br/>- Khi hết 6s hoặc đã quét hết điểm → trả về Failure"]

    ACT_WANDER["<b>ActionNode: AIActions.Wander (Nhánh 4: Mặc định)</b><br/>- ActiveBehaviour = Wander<br/>- Lấy mẫu điểm mới trên NavMesh (bán kính 6m, quạt ±95°)<br/>- MoveTo(Destination) → Running"]

    ROOT -->|"Ưu tiên 1"| SEQ_SHOOT
    ROOT -->|"Ưu tiên 2"| SEQ_CHASE
    ROOT -->|"Ưu tiên 3"| ACT_SEARCH
    ROOT -->|"Ưu tiên 4 (Fallback)"| ACT_WANDER

    SEQ_SHOOT --> COND_SHOOT & ACT_SHOOT
    SEQ_CHASE --> COND_CHASE & ACT_CHASE

    style ROOT fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style SEQ_SHOOT fill:#ffcdd2,stroke:#c62828,stroke-width:2px,color:#000
    style SEQ_CHASE fill:#ffe0b2,stroke:#ef6c00,stroke-width:2px,color:#000
    style ACT_SEARCH fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style ACT_WANDER fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
```
*Hình 3.11. Sơ đồ cây hành vi (Behavior Tree) của NPC Đi săn (`ChaserAIBrain` – 9 nodes, 4 mức ưu tiên)*

*Bảng 3.10. Đặc tả thứ tự ưu tiên các nhánh điều kiện và hành động của cây hành vi `ChaserAIBrain`*

| Thứ tự ưu tiên | Tổ hợp Node trên cây | Điều kiện kích hoạt | Hành động thực thi & Trạng thái trả về |
| :-: | :--- | :--- | :--- |
| **1 (Cao nhất)** | `Sequence` (`CanShoot` $\rightarrow$ `AimAndShoot`) | Có mục tiêu nhìn thấy (`CurrentTarget != null`), khoảng cách phẳng $\le 6,0\text{m}$ và súng (`Ability 0`) đã hồi chiêu. | Ghi nhớ tọa độ mục tiêu vào `bb.Destination`, tiếp tục `MoveTo(targetPos)` để áp sát, tính vector hướng ngắm phẳng và gọi `UseAbility(0, aim)` bắn đạn trứng. Trả về `Running`. |
| **2** | `Sequence` (`HasTarget` $\rightarrow$ `ChaseTarget`) | Có mục tiêu nhìn thấy trong tầm $12\text{m}$ (`CurrentTarget != null`) nhưng ngoài tầm bắn $6\text{m}$ hoặc súng đang hồi chiêu. | Ghi nhớ tọa độ mục tiêu vào `bb.Destination`; nếu kỹ năng `SpeedBoost` (`Ability 1`) sẵn sàng thì tự động kích hoạt để rút ngắn khoảng cách; gọi `MoveTo(targetPos)`. Trả về `Running`. |
| **3** | `ActionNode` (`SearchBranch`) | Không nhìn thấy mục tiêu (`HasTarget == false`), nhưng vừa mất dấu từ nhịp trước (`ChaserHadTarget == true`) hoặc đang trong chu kỳ tìm kiếm dở dang (`SearchStartedAt > 0`). | Nhịp đầu mất dấu: đi tới vị trí thấy cuối `bb.Destination.Value` và sinh 4 điểm quét bán kính $4\text{m}$. Các nhịp sau (trong vòng $6\text{s}$): lần lượt đi qua 4 điểm quét (`SearchStep`), trả về `Running`. Nếu hết $6\text{s}$, quét xong 4 điểm hoặc không có điểm hợp lệ: đặt `SearchStartedAt = 0` và trả về `Failure` để rơi xuống `Wander`. |
| **4 (Mặc định)** | `ActionNode` (`AIActions.Wander`) | Cả 3 nhánh trên đều trả về `Failure` (không thấy mục tiêu và không trong trạng thái lùng sục). | Kiểm tra nếu chưa có `Destination` hoặc đã đến gần đích $\le 1,5\text{m}$ thì chọn điểm ngẫu nhiên mới trên `NavMesh` theo hình quạt $\pm 95^\circ$ phía trước mặt và gọi `MoveTo`. Trả về `Running`. |

Một chi tiết kỹ thuật rất tiêu biểu cho cơ chế **Tick-based / Polling BT** nằm ở hàm `ChaserAIBrain.Decide(Blackboard bb)`: vì cây hành vi không có hàm `OnExit()` khi rời khỏi trạng thái `Chase` như FSM, ngay sau khi `base.Decide(bb)` chạy xong, `ChaserAIBrain` cập nhật cờ `bb.ChaserHadTarget = hasTarget`, và nếu `hasTarget == true` thì xóa `bb.SearchStartedAt = 0f` để hủy ngay mọi phiên lùng sục cũ.

#### 3.2.7. Thiết kế và cài đặt cây hành vi phe Chạy trốn (RunnerAIBrain) và chế độ Phân thân
Lớp `RunnerAIBrain` (`Assets/Scripts/AI/RunnerAIBrain.cs`) kế thừa `BehaviourTreeBrain` và hiện thực giao diện `IRunnerCloneBrain`. Cây hành vi của Runner cũng gồm **9 nút**, nhưng được tổ chức theo cấu trúc **`Selector` lồng bên trong `Sequence`** để biểu diễn tư duy hai bước khi gặp nguy hiểm: *Khi bị đe dọa (`ThreatNear`), ưu tiên tìm chỗ nấp sau vật cản (`CanHide` $\rightarrow$ `HideInCover`), nếu không tìm được chỗ nấp thì mới chạy trốn ngoài khoảng trống kết hợp tung kỹ năng (`EscapeAndFlee`)* (Hình 3.12, Bảng 3.11):

```csharp
protected override Node BuildTree()
{
    return new Selector(
        new Sequence(
            new ConditionNode(RunnerActions.ThreatNear),
            new Selector(
                new Sequence(
                    new ConditionNode(CanHide),
                    new ActionNode(HideInCover)),
                new ActionNode(RunnerActions.EscapeAndFlee))),
        new ActionNode(AIActions.Wander));
}
```

```mermaid
flowchart TB
    R_ROOT["<b>Selector (Root)</b><br/><i>Duyệt ưu tiên từ trái sang phải mỗi 0,125s</i>"]

    R_SEQ_THREAT["<b>Sequence (Nhánh 1: Xử lý mối đe dọa)</b>"]
    R_COND_THREAT["<b>ConditionNode: ThreatNear</b><br/>Kiểm tra NearestThreat với trễ Hysteresis:<br/>- Vào trạng thái trốn khi d ≤ 9,0m<br/>- Thoát trạng thái trốn khi d > 12,15m (1,35x)"]

    R_SEL_EVADE["<b>Selector lồng (Chọn cách thoát thân)</b>"]
    R_SEQ_HIDE["<b>Sequence (Ưu tiên 1.1: Ẩn nấp)</b>"]
    R_COND_HIDE["<b>ConditionNode: CanHide</b><br/>- Nếu IsClone == true → trả về false<br/>- Quét 12 hướng bán kính 10m (TryFindCoverPoint)<br/>- Nếu tìm thấy điểm khuất LOS Chaser:<br/>  Lưu vào bb.CoverPoint & trả về Success"]
    R_ACT_HIDE["<b>ActionNode: HideInCover</b><br/>- ActiveBehaviour = Hide<br/>- Nếu SpeedBoost (Ability 0) sẵn sàng → kích hoạt<br/>- MoveTo(bb.CoverPoint.Value) → Running"]

    R_ACT_FLEE["<b>ActionNode: EscapeAndFlee (Ưu tiên 1.2: Chạy trốn)</b><br/>- ActiveBehaviour = Flee<br/>- Nếu !IsClone: tự bật SpeedBoost (Slot 0) & Decoy (Slot 1)<br/>- Quét 7 góc (0°, ±40°, ±80°, ±120° + CloneBias)<br/>- MoveTo(bestFleePoint) → Running"]

    R_ACT_WANDER["<b>ActionNode: AIActions.Wander (Nhánh 2: Mặc định)</b><br/>- ActiveBehaviour = Wander<br/>- Đi dạo có định hướng trên NavMesh → Running"]

    R_ROOT -->|"Ưu tiên 1 (Có đe dọa)"| R_SEQ_THREAT
    R_ROOT -->|"Ưu tiên 2 (An toàn)"| R_ACT_WANDER

    R_SEQ_THREAT --> R_COND_THREAT & R_SEL_EVADE
    R_SEL_EVADE -->|"Ưu tiên 1.1"| R_SEQ_HIDE
    R_SEL_EVADE -->|"Ưu tiên 1.2 (Fallback)"| R_ACT_FLEE
    R_SEQ_HIDE --> R_COND_HIDE & R_ACT_HIDE

    style R_ROOT fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#000
    style R_SEQ_THREAT fill:#ffcdd2,stroke:#c62828,stroke-width:2px,color:#000
    style R_SEL_EVADE fill:#ffe0b2,stroke:#ef6c00,stroke-width:2px,color:#000
    style R_SEQ_HIDE fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style R_ACT_FLEE fill:#f8bbd0,stroke:#ad1457,stroke-width:2px,color:#000
    style R_ACT_WANDER fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
```
*Hình 3.12. Sơ đồ cây hành vi (Behavior Tree) của NPC Chạy trốn (`RunnerAIBrain` – 9 nodes, `Selector` lồng nhau)*

*Bảng 3.11. Đặc tả thứ tự ưu tiên các nhánh điều kiện và hành động của cây hành vi `RunnerAIBrain`*

| Thứ tự ưu tiên | Tổ hợp Node trên cây | Điều kiện kích hoạt | Hành động thực thi & Trạng thái trả về |
| :-: | :--- | :--- | :--- |
| **1.1 (Cao nhất)** | `Sequence(ThreatNear)` $\rightarrow$ `Selector` $\rightarrow$ `Sequence(CanHide → HideInCover)` | Có Chaser trong vùng đe dọa có trễ (`ThreatNear == true`, $d \le 9\text{m}$), nhân vật **không phải phân thân** (`!bb.IsClone`) và hàm `TryFindCoverPoint` tìm được điểm `point` trên `NavMesh` trong bán kính $10\text{m}$ bị tường chắn đường nhìn từ Chaser. | `CanHide` lưu tọa độ vào `bb.CoverPoint`; ngay sau đó `HideInCover` đặt `ActiveBehaviour = Hide`, kích hoạt `SpeedBoost` (`Ability 0`) nếu sẵn sàng và gọi `MoveTo(bb.CoverPoint.Value)` để lao vào sau bức tường. Trả về `Running`. |
| **1.2** | `Sequence(ThreatNear)` $\rightarrow$ `Selector` $\rightarrow$ `ActionNode(EscapeAndFlee)` | Có Chaser trong vùng đe dọa (`ThreatNear == true`), nhưng không tìm được chỗ nấp khuất tầm nhìn quanh đó (hoặc nhân vật là phân thân `IsClone == true`). | Đặt `ActiveBehaviour = Flee`; nếu `!bb.IsClone` thì kích hoạt cả `SpeedBoost` (`Ability 0`) và `Decoy` (`Ability 1`) khi sẵn sàng; gọi `PickBestFleePoint` quét 7 góc thoát hiểm trên `NavMesh` và `MoveTo` điểm tối ưu. Trả về `Running`. |
| **2 (Mặc định)** | `ActionNode` (`AIActions.Wander`) | Không có Chaser đe dọa (`ThreatNear == false`, đồng thời đặt lại `bb.IsFleeing = false`). | Đi dạo tự nhiên trên `NavMesh` với góc quạt ưu tiên hướng nhìn hiện tại $\pm 95^\circ$. Trả về `Running`. |

#### 3.2.8. Xây dựng phiên bản đối chứng Finite State Machine (ChaserFsmBrain và RunnerFsmBrain)
Để phục vụ mục tiêu nghiên cứu số 5 (so sánh định tính và định lượng giữa BT và FSM), nhóm xây dựng gói `ChaseGame.AI.Fsm` (`Assets/Scripts/AI/Fsm/`) theo mẫu thiết kế *State Pattern* kết hợp **Bảng chuyển tiếp tường minh (*Explicit Transition Table*)**:
- Giao diện `IFsmState` định nghĩa vòng đời chuẩn của một trạng thái gồm `Name`, `Enter(Blackboard)`, `Tick(Blackboard)` và `Exit(Blackboard)`. Lớp `ActionState` bọc một hàm hành động tĩnh thành một `IFsmState` gọn nhẹ; các trạng thái cần bộ nhớ riêng qua nhiều nhịp tick được viết thành lớp trạng thái riêng (`SearchState` trong `ChaserFsmBrain` và `HideState` trong `RunnerFsmBrain`).
- Lớp `FsmTransition` biểu diễn một bộ ba $(From, Condition, To)$. Trong mỗi nhịp `StateMachine.Tick(Blackboard bb)`, máy trạng thái quét tuần tự danh sách `transitions`: nếu một dòng có `t.From == Current` (hoặc `t.From == null` ở biến thể any-state), `t.To != Current` và `t.Condition(bb) == true`, máy lập tức gọi `Current.Exit(bb)`, cập nhật `Current = t.To`, gọi `Current.Enter(bb)` rồi dừng quét bảng để gọi `Current.Tick(bb)`.

Hình 3.13 và Bảng 3.12 mô tả toàn bộ đồ thị trạng thái và bảng chuyển tiếp của `ChaserFsmBrain` (4 trạng thái, 11 chuyển tiếp) và `RunnerFsmBrain` (3 trạng thái, 6 chuyển tiếp).

```mermaid
flowchart LR
    subgraph CHASER_FSM["(a) ChaserFsmBrain (4 Trạng thái, 11 Chuyển tiếp)"]
        direction TB
        CW(("Wander<br/>(Khởi đầu)"))
        CC(("Chase"))
        CS(("Shoot"))
        CSR(("SearchState<br/>(Giữ riêng: lastSeen,<br/>points, startedAt, index)"))

        CW -->|"1. CanShoot"| CS
        CW -->|"2. ChaseNotShoot"| CC
        CC -->|"3. CanShoot"| CS
        CC -->|"4. CanStartSearch"| CSR
        CC -->|"5. NoTarget"| CW
        CS -->|"6. ChaseNotShoot"| CC
        CS -->|"7. CanStartSearch"| CSR
        CS -->|"8. NoTarget"| CW
        CSR -->|"9. CanShoot"| CS
        CSR -->|"10. ChaseNotShoot"| CC
        CSR -->|"11. search.IsOver"| CW
    end

    subgraph RUNNER_FSM["(b) RunnerFsmBrain (3 Trạng thái, 6 Chuyển tiếp)"]
        direction TB
        RW(("Wander<br/>(Khởi đầu)"))
        RF(("Flee"))
        RH(("HideState<br/>(Giữ riêng:<br/>point, hasPoint)"))

        RW -->|"1. hide.HasCover"| RH
        RW -->|"2. ThreatNear"| RF
        RF -->|"3. hide.HasCover"| RH
        RF -->|"4. NoThreat"| RW
        RH -->|"5. hide.LostCover"| RF
        RH -->|"6. NoThreat"| RW
    end

    style CSR fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style RH fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
```
*Hình 3.13. Sơ đồ máy trạng thái hữu hạn đối chứng của hai phe (`ChaserFsmBrain`: 4 trạng thái, 11 chuyển tiếp; `RunnerFsmBrain`: 3 trạng thái, 6 chuyển tiếp)*

*Bảng 3.12. Bảng chuyển tiếp trạng thái tường minh của `ChaserFsmBrain` (11 chuyển tiếp) và `RunnerFsmBrain` (6 chuyển tiếp)*

| Bộ não FSM | STT | Từ trạng thái (`From`) | Điều kiện kích hoạt (`Condition`) | Tới trạng thái (`To`) | Ghi chú về thứ tự ưu tiên trong bảng |
| :--- | :-: | :--- | :--- | :--- | :--- |
| **`ChaserFsmBrain`**<br>*(4 States, 11 Transitions)* | 1 | `Wander` | `ChaserActions.CanShoot` | `Shoot` | Ưu tiên Bắn trước Đuổi khi từ Tuần tra phát hiện mục tiêu ngay trong tầm $6\text{m}$. |
| | 2 | `Wander` | `ChaseNotShoot` (`HasTarget && !CanShoot`) | `Chase` | Phát hiện mục tiêu ở khoảng cách $6\text{m} < d \le 12\text{m}$. *(Không có cạnh `Wander → Search` vì đang đi tuần thì chưa từng có mục tiêu để mất dấu)*. |
| | 3 | `Chase` | `ChaserActions.CanShoot` | `Shoot` | Đuổi kịp mục tiêu vào tầm bắn và súng đã hồi chiêu. |
| | 4 | `Chase` | `CanStartSearch` (`!HasTarget && Destination.HasValue`) | `Search` | Mất dấu mục tiêu sau góc tường $\rightarrow$ chuyển sang lùng sục quanh vị trí cuối. |
| | 5 | `Chase` | `NoTarget` (`!HasTarget`) | `Wander` | Dự phòng khi mất mục tiêu mà không có tọa độ `Destination` (đặt dưới dòng 4). |
| | 6 | `Shoot` | `ChaseNotShoot` | `Chase` | Vừa bắn xong (súng vào hồi chiêu) hoặc mục tiêu chạy ra ngoài $6\text{m}$ nhưng vẫn trong tầm nhìn $12\text{m}$. |
| | 7 | `Shoot` | `CanStartSearch` | `Search` | Mục tiêu khuất tầm nhìn ngay sau pha bắn. |
| | 8 | `Shoot` | `NoTarget` | `Wander` | Dự phòng rơi về tuần tra. |
| | 9 | `Search` | `ChaserActions.CanShoot` | `Shoot` | Trong lúc đang lùng sục thì bắt gặp lại mục tiêu ngay trong tầm bắn. |
| | 10 | `Search` | `ChaseNotShoot` | `Chase` | Trong lúc đang lùng sục thì thấy lại mục tiêu ở tầm xa. |
| | 11 | `Search` | `search.IsOver` (Hết $6\text{s}$ hoặc đã đi hết 4 điểm quét) | `Wander` | Kết thúc phiên lùng sục không tìm thấy ai $\rightarrow$ quay về đi tuần. |
| **`RunnerFsmBrain`**<br>*(3 States, 6 Transitions)* | 1 | `Wander` | `hide.HasCover` (`ThreatNear && TryFindCoverPoint`) | `Hide` | Đang đi dạo gặp Chaser và quanh đó có tường che $\rightarrow$ ưu tiên vào chỗ nấp trước. |
| | 2 | `Wander` | `RunnerActions.ThreatNear` | `Flee` | Đặt ngay dưới dòng 1: bị đe dọa nhưng không có chỗ nấp (hoặc là phân thân) $\rightarrow$ chạy trốn. |
| | 3 | `Flee` | `hide.HasCover` | `Hide` | Đang chạy trốn ngoài đường trống thì chạy ngang qua khu vực có vật cản che tầm nhìn. |
| | 4 | `Flee` | `NoThreat` (`!ThreatNear`, vượt ngưỡng $12,15\text{m}$) | `Wander` | Đã cắt đuôi được Chaser ra ngoài bán kính thoát trễ. |
| | 5 | `Hide` | `hide.LostCover` (`ThreatNear && !HasCover`) | `Flee` | Chaser đi vòng qua bức tường làm điểm nấp bị lộ tầm nhìn $\rightarrow$ chuyển sang chạy trốn. |
| | 6 | `Hide` | `NoThreat` (`!ThreatNear`) | `Wander` | Chaser đã bỏ đi xa ngoài bán kính $12,15\text{m}$ $\rightarrow$ an toàn quay lại đi dạo. |

#### 3.2.9. Bộ công cụ đo đạc thống kê quyết định (DecisionStats) và mô hình chuỗi tăng dần (PriorityModel)
Để thu thập số liệu định lượng khách quan cho Phần 4, hai công cụ đo đạc chuyên dụng đã được cài đặt trực tiếp trong mã nguồn:
1. **`DecisionStats` (`Assets/Scripts/AI/DecisionStats.cs`):** Mỗi `AIBrain` sở hữu một đối tượng `DecisionStats` ghi nhận ở từng nhịp tick trong trận đấu: tổng số lần quyết định (`Ticks`), tổng và giá trị cực đại của thời gian chạy cảm biến (`TotalSenseMs`, `MaxSenseMs`), tổng và giá trị cực đại của thời gian chạy hàm quyết định (`TotalDecideMs`, `MaxDecideMs`), cùng số lần NPC đổi sang một hành vi khác với nhịp liền trước (`BehaviourChanges`).
2. **`PriorityModel` (`Assets/Scripts/AI/Analysis/PriorityModel.cs`):** Bộ sinh mô hình tổng hợp cho bài toán $N = 2\dots 10$ hành vi ưu tiên trên `SyntheticBlackboard` (chứa mảng $N-1$ cờ boolean `Flags` và biến `LastAction`), xây dựng tự động 4 biến thể để đo kích thước cấu trúc và thời gian chọn nhánh thuần túy (`ns/tick`):
   - `BuildTree(n)`: Cây BT chuẩn gồm 1 `Selector` gốc, $N-1$ nhánh `Sequence(ConditionNode, ActionNode)` và 1 `ActionNode` mặc định (tổng cộng $3N - 1$ nút).
   - `BuildPureFsm(n)`: Máy trạng thái gồm $N$ trạng thái và $N(N - 1)$ chuyển tiếp tự chứa điều kiện đầy đủ (`TriggerWins`: cờ đích bật và mọi cờ ưu tiên cao hơn đều tắt).
   - `BuildOrderedFsm(n)`: Cùng bảng $N(N - 1)$ chuyển tiếp như `BuildPureFsm`, nhưng điều kiện mỗi dòng tận dụng thứ tự duyệt bảng giống như `ChaserFsmBrain` để chỉ phải kiểm tra 1–2 cờ boolean.
   - `BuildAnyStateFsm(n)`: Bảng chuyển tiếp rút gọn gồm $N$ dòng với `From = null`.

Hình 3.14 minh họa trực quan các tia cảm biến thị giác (`Raycast LOS`) và điểm chọn hướng chiến thuật của NPC trên bản đồ 3D trong quá trình vận hành thực tế.

![Hình 3.14. Hình chụp trực quan hóa Gizmos/Debug hành vi chiến thuật của NPC trong Scene/Game View: tia kiểm tra tầm nhìn Raycast LOS của Chaser, điểm lùng sục Search và điểm ẩn nấp CoverPoint sau tường của Runner](screenshots/fig3_14_ai_debug_gizmos.png)
*Hình 3.14. Hình chụp trực quan hóa Gizmos/Debug hành vi chiến thuật của NPC trong Scene/Game View: tia kiểm tra tầm nhìn `Raycast LOS` của Chaser, 4 điểm lùng sục `Search` và điểm ẩn nấp `CoverPoint` sau tường của Runner*

---

### 3.3. Tiểu kết chương

Phần 3 đã trình bày toàn diện thiết kế và cài đặt của trò chơi **ChaseGame** cùng hệ thống AI điều khiển NPC. Về mặt kiến trúc trò chơi, mô hình tách biệt **Brain – Body** lắp ráp qua **VContainer DI** và cơ chế **Hybrid Movement** (`Mode.Direction` / `Mode.Agent`) cho phép một Prefab nhân vật duy nhất vận hành đồng nhất cho cả người chơi, NPC và phân thân mồi nhử `Decoy`, đi kèm hệ thống Camera Orbit chống xuyên tường, 3 kỹ năng chiến thuật (`Gun`/`EggProjectile`, `SpeedBoost`, `Decoy`), lồng giam vật lý `Cage` và vòng đời trận đấu 4 giai đoạn (`RoleReveal`, `HeadStart` 10s, `Playing` 90s, `Ended`).

Về hệ thống AI trọng tâm, lõi **Tick-based / Polling Behavior Tree** thuần C# vận hành ở tần số điều tiết $8\text{ Hz}$ lệch pha ngẫu nhiên đã được cài đặt hoàn chỉnh cùng bộ nhớ `Blackboard` và cảm biến `Sensor` (kiểm tra LOS xuyên đồng đội, khóa mục tiêu `Stickiness` $0,64$). Cây hành vi 9 nút của `ChaserAIBrain` (*Bắn $\succ$ Đuổi $\succ$ Lùng sục $\succ$ Tuần tra*) và `RunnerAIBrain` (*Nấp sau vật cản $\succ$ Chạy trốn đa góc $\succ$ Đi dạo*) cùng hai máy trạng thái đối chứng `ChaserFsmBrain` (11 chuyển tiếp) và `RunnerFsmBrain` (6 chuyển tiếp) đã sẵn sàng để bước vào kiểm thử tính đúng đắn và đánh giá thực nghiệm định lượng ở Phần 4.

---

## PHẦN 4: ĐÁNH GIÁ KẾT QUẢ

Phần này đánh giá kết quả đạt được của đề tài trên ba phương diện: (1) kết quả xây dựng sản phẩm trò chơi **ChaseGame**, (2) kiểm thử tính đúng đắn của mã nguồn qua hệ thống Unit Test (EditMode) và Scenario Test (PlayMode), và (3) kết quả thực nghiệm đối chứng định lượng giữa kiến trúc **Tick-based Behavior Tree** và **Finite State Machine** trên 240 trận mô phỏng tự động cùng chuỗi mô hình quy mô tăng dần $N = 2\dots 10$. Cuối chương, các kết quả được đối chiếu trực tiếp với năm mục tiêu nghiên cứu đã đặt ra ở Lời mở đầu, đồng thời chỉ rõ các hạn chế hiện tại và hướng phát triển.

### 4.1. Kết quả xây dựng sản phẩm

Sản phẩm thực nghiệm của đề tài là tựa game đuổi bắt 3D bất đối xứng **ChaseGame** hoạt động hoàn chỉnh từ màn hình Menu chính, mở thẻ công bố vai trò, giai đoạn chạy trước 10 giây, trận đấu chính 90 giây cho tới màn hình tổng kết Thắng/Thua. Toàn bộ dự án được tổ chức chặt chẽ theo 3 assembly (`ChaseGame.asmdef`, `ChaseGame.Tests.EditMode.asmdef`, `ChaseGame.Tests.PlayMode.asmdef`), biên dịch sạch với 0 lỗi và 0 cảnh báo. Bảng 4.1 tổng hợp các thành phần đã hoàn thành của sản phẩm.

*Bảng 4.1. Các thành phần đã hoàn thành của sản phẩm ChaseGame*

| Nhóm phân hệ | Kết quả đạt được | Mục trình bày |
| :--- | :--- | :---: |
| **Thực thể & Di chuyển lai (`Characters`)** | Hoàn thiện `Character` (Command Gating tách biệt `CaptureState.Jailed` và `IsActionLocked`), `CharacterStats` (`ChaserStats` $5\text{ m/s}$, `RunnerStats` $6\text{ m/s}$), `CharacterMovement` hợp nhất `Mode.Direction` và `Mode.Agent` với nội suy `Slerp` và xoay thân $540^\circ/\text{s}$, `CharacterAnimationController` (BlendTree). | `3.1.3`, `3.1.4`, `3.1.9` |
| **Điều khiển & Camera (`Brains`, `Input`)** | Hoàn thiện `PlayerBrain` (`ToCameraRelativeMove`), `InputSystemService`, Adapter `UltimateJoystickInput`, vùng vuốt đa điểm `CameraLookTouchPad` chuẩn hóa theo `Screen.dpi` và `SimpleFollowCamera` (Orbit 3D $[-10^\circ, +65^\circ]$ kèm `SphereCast` chống xuyên tường). | `3.1.2`, `3.1.5` |
| **Bộ ba Kỹ năng & Lồng giam (`Abilities`, `Match`)** | Hoàn thiện `Gun` + đạn trứng bay `EggProjectile` (tầm bắn $6\text{m}$, hồi chiêu $2,8\text{s}$, tốc độ $14,5\text{ m/s}$, `SphereCastAll` chống xuyên mục tiêu), `SpeedBoost` (Runner $\times 1,65$ trong $3\text{s}$, hồi $5,5\text{s}$; Chaser $\times 1,45$ trong $2,5\text{s}$, hồi $8\text{s}$), phân thân AI độc lập `Decoy` + `DecoyLure` (tách hướng $\pm 55^\circ$, tồn tại $4\text{s}$, hồi $7\text{s}$), cùng dịch vụ bắt giam `JailService` dựng lồng giam vật lý `Cage` (`NavMeshObstacle` avoidance). | `3.1.6`, `3.1.7` |
| **Vòng đời trận đấu & Giao diện (`Match`, `Menu`)** | Hoàn thiện `SpawnManager` (4v4, chia phe ngẫu nhiên), `TeamRoster`, `MatchController`, `MatchEvaluator`, `MatchClock`, `MainMenuView`, `RoleRevealView` (lật thẻ 3D), `MatchHudView` (đếm ngược `3 – 2 – 1 – READY!`), `AbilityButtonView` (có `Aim Assist`), `PausePanel` và `MatchEndView`. | `3.1.8`, `3.1.9`, `3.1.10` |
| **Lõi Tick-based BT & Cảm biến (`AI.BehaviourTree`, `AI`)** | Hoàn thiện gói BT thuần C# (`Node`, `NodeStatus`, `Selector`, `Sequence`, `ConditionNode`, `ActionNode`, `BehaviourTreeStats`), `Blackboard`, `AIConfig`, khung `AIBrain` (`TickRateHz = 8 Hz` lệch pha ngẫu nhiên) và cảm biến `Sensor` (`HasLineOfSight` xuyên đồng đội, `NearestVisible` với `StickinessBias = 0,64` và `RetainRadius = 1,15x`). | `3.2.1` – `3.2.4` |
| **Bộ não AI 2 phe & Khung đối chứng FSM (`AI`, `AI.Fsm`)** | Hoàn thiện thư viện `AIActions`/`ChaserActions`/`RunnerActions`, hai bộ não BT (`ChaserAIBrain` 9 nodes, `RunnerAIBrain` 9 nodes), hai bộ não FSM tương đương (`ChaserFsmBrain` 4 states / 11 transitions, `RunnerFsmBrain` 3 states / 6 transitions), cùng bộ công cụ đo `DecisionStats` và `PriorityModel`. | `3.2.5` – `3.2.9` |

Hình 4.1 tổng hợp các màn hình chính của sản phẩm *ChaseGame* hoàn chỉnh khi vận hành thực tế.

![Hình 4.1. Tổng hợp hình ảnh sản phẩm ChaseGame hoàn chỉnh qua các màn hình: Menu chính (MainMenuView), Trận đấu 4v4 đang diễn ra và Bảng kết quả cuối trận (MatchEndView)](screenshots/fig4_1_product_overview.png)
*Hình 4.1. Tổng hợp hình ảnh sản phẩm ChaseGame hoàn chỉnh qua các màn hình: Menu chính (`MainMenuView`), Trận đấu 4v4 đang diễn ra và Bảng kết quả cuối trận (`MatchEndView`)*

---

### 4.2. Kiểm thử tính đúng đắn (Verification)

Tính đúng đắn của toàn bộ các phân hệ được kiểm chứng tự động bằng **Unity Test Framework (NUnit)** ở cả hai chế độ EditMode và PlayMode (Bảng 4.2).

#### 4.2.1. Kiểm thử đơn vị trong EditMode
Bộ kiểm thử EditMode (`Assets/Tests/EditMode/`) kiểm tra độc lập từng đơn vị thuật toán ở tốc độ cao mà không cần nạp cảnh 3D:
- **Kiểm thử lõi Behavior Tree và FSM:** `SelectorTests`, `SequenceTests`, `BehaviourTreeLeafTests`, `BehaviourTreeIntegrationTests` và `StateMachineTests` xác nhận tính đúng đắn của cơ chế ngắt mạch (*short-circuit*), thứ tự duyệt từ trái sang phải và quy tắc kích hoạt `Enter`/`Tick`/`Exit` khi chuyển trạng thái.
- **Kiểm thử sự tương đương tuyệt đối trên mô hình tổng hợp (`PriorityModelTests`):** Với mọi quy mô $N = 2\dots 10$ hành vi, bài kiểm tra duyệt vét cạn toàn bộ $2^{N-1}$ tổ hợp cờ điều kiện `Flags` từ mọi trạng thái xuất phát $0\dots N-1$, chứng minh cả 4 mô hình (`BuildTree`, `BuildPureFsm`, `BuildOrderedFsm`, `BuildAnyStateFsm`) luôn chọn đúng cùng một hành vi ưu tiên cao nhất.
- **Kiểm thử bộ não hai phe (`ChaserAIBrainTests`, `RunnerAIBrainTests`):** Kiểm tra từng nhánh quyết định bằng `TickForTests()` trên `Blackboard` dựng sẵn (bắn khi trong tầm và súng sẵn, đuổi và bật `SpeedBoost` khi thấy mục tiêu ngoài tầm bắn, ghi nhớ tọa độ cuối và quét điểm lùng sục `Search` khi mất dấu, tìm điểm nấp `Hide`, chạy trốn đa góc có trễ `Flee Hysteresis` và hành vi phân thân `IsClone`).
- **Kiểm thử toán học di chuyển, cảm biến và luật trận đấu:** `CharacterMovementMathTests`, `CharacterCommandGatingTests`, `SensorSelectionTests`, `CooldownTimerTests`, `GunTargetingTests`, `JailServiceTests`, `TeamRosterTests`, `MatchEvaluatorTests`, `MatchControllerTests`, `SpawnManagerTests`.

#### 4.2.2. Kiểm thử tích hợp kịch bản tình huống trong PlayMode (C1–C5 và R1–R5)
Trong PlayMode (`Assets/Tests/PlayMode/`), hệ thống tự động dựng mặt phẳng `NavMesh` (kèm tường chắn khi cần) ngay lúc chạy để kiểm định 10 kịch bản tình huống thực tế. Đặc biệt, mỗi kịch bản đều được tham số hóa bằng `[TestCase(BrainKind.BehaviourTree)]` và `[TestCase(BrainKind.Fsm)]` để chạy cho **cả bản BT lẫn bản FSM**:
- **5 kịch bản phe Đi săn (`Chaser`)**:
  - `C1` (*Rượt đuổi*): Runner đứng trong tầm nhìn ($12\text{m}$) nhưng ngoài tầm bắn ($6\text{m}$) $\rightarrow$ Chaser tự động di chuyển thu hẹp khoảng cách.
  - `C2` (*Bắn và bắt giam*): Runner trong tầm bắn ($6\text{m}$) và súng sẵn sàng $\rightarrow$ Chaser bắn đạn trứng, nhốt Runner vào lồng `Cage` (`CaptureState == Jailed`).
  - `C3` (*Tuần tra khi rảnh*): Không có Runner nào trong tầm nhìn $\rightarrow$ Chaser tự chọn điểm đi tuần trên `NavMesh` và rời khỏi vị trí xuất phát.
  - `C4` (*Nhớ vị trí nhìn thấy cuối cùng*): Runner đang bị đuổi thì rẽ khuất sau bức tường chắn $\rightarrow$ Chaser không quay ngoắt $180^\circ$ về điểm tuần tra cũ mà tiếp tục tiến tới tọa độ nhìn thấy cuối cùng.
  - `C5` (*Lùng sục khu vực mất dấu – sau mở rộng*): Khi mất dấu mục tiêu, Chaser chuyển sang hành vi `Search`, đi tới vị trí cuối và quét các điểm xung quanh trong khoảng thời gian cấu hình trước khi quay về `Wander`; nếu thấy lại mục tiêu giữa chừng thì lập tức quay lại `Chase`/`Shoot`.
- **5 kịch bản phe Chạy trốn (`Runner`)**:
  - `R1` (*Chạy trốn tăng khoảng cách*): Chaser tiến vào bán kính đe dọa ($9\text{m}$) $\rightarrow$ Runner chạy ngược hướng làm khoảng cách tăng lên.
  - `R2` (*Kích hoạt kỹ năng thoát thân*): Khi bị đe dọa và kỹ năng sẵn sàng $\rightarrow$ Runner tự động kích hoạt `SpeedBoost` và sinh phân thân `Decoy`.
  - `R3` (*Thoát góc tường chết*): Runner bị Chaser dồn sát góc tường chắn phía sau lưng $\rightarrow$ thuật toán quét 7 góc chọn được hướng rẽ sang bên hợp lệ trên `NavMesh`, không bị kẹt đứng yên.
  - `R4` (*Chống giật trạng thái ở biên – Hysteresis*): Khi khoảng cách giữ ở mức $1,2 \times R_{\text{threat}} = 10,8\text{m}$ (nằm ngoài ngưỡng vào $9,0\text{m}$ nhưng trong ngưỡng thoát $12,15\text{m}$) $\rightarrow$ Runner giữ nguyên trạng thái `Flee` cho tới khi vượt ngưỡng thoát $12,15\text{m}$, không bị nhảy qua lại với `Wander`.
  - `R5` (*Ẩn nấp sau vật cản – sau mở rộng*): Khi bị Chaser đe dọa và gần đó có bức tường chắn $\rightarrow$ Runner chọn hành vi `Hide` và di chuyển tới điểm khuất đường nhìn (`HasLineOfSight == false`) từ phía Chaser.

*Bảng 4.2. Tổng hợp các bộ kiểm thử đơn vị (EditMode) và kiểm thử kịch bản tình huống (PlayMode)*

| Phân loại kiểm thử | Phạm vi kiểm chứng | Số lượng & Kịch bản | Kết quả trên BT | Kết quả trên FSM |
| :--- | :--- | :--- | :---: | :---: |
| **EditMode Unit Tests** | Lõi BT, lõi FSM, `PriorityModel` ($N=2..10$), toán học di chuyển, `Sensor` Stickiness, Kỹ năng, `JailService`, `MatchEvaluator` | Toàn bộ 20+ tệp kiểm thử EditMode | **100% Pass** | **100% Pass** |
| **PlayMode – Chaser (`C1–C5`)** | Đuổi (`C1`), Bắn & Nhốt lồng (`C2`), Tuần tra (`C3`), Nhớ vị trí cuối (`C4`), Lùng sục khi mất dấu (`C5`) | 5 kịch bản $\times$ 2 kiến trúc = 10 ca kiểm thử | **5/5 Pass** | **5/5 Pass** |
| **PlayMode – Runner (`R1–R5`)** | Chạy trốn (`R1`), Dùng `SpeedBoost`/`Decoy` (`R2`), Thoát góc tường (`R3`), Chống giật `Hysteresis` (`R4`), Nấp sau tường (`R5`) | 5 kịch bản $\times$ 2 kiến trúc = 10 ca kiểm thử | **5/5 Pass** | **5/5 Pass** |

Việc cả 4 bộ não (`ChaserAIBrain`, `RunnerAIBrain`, `ChaserFsmBrain`, `RunnerFsmBrain`) cùng vượt qua 100% các kịch bản `C1–C5` và `R1–R5` (Hình 4.2) là bằng chứng thực nghiệm khẳng định **phiên bản FSM đối chứng đã được cài đặt chuẩn xác và tương đương hoàn toàn về mặt hành vi với phiên bản Behavior Tree**.

![Hình 4.2. Hình chụp cửa sổ Unity Test Runner xác nhận 100% các bài kiểm thử đơn vị (EditMode) và 10 kịch bản tình huống (PlayMode C1–C5, R1–R5) vượt qua kiểm định trên cả BT và FSM](screenshots/fig4_2_test_runner_pass.png)
*Hình 4.2. Hình chụp cửa sổ `Unity Test Runner` xác nhận 100% các bài kiểm thử đơn vị (EditMode) và 10 kịch bản tình huống (PlayMode `C1–C5`, `R1–R5`) vượt qua kiểm định trên cả BT và FSM*

---

### 4.3. Thực nghiệm đánh giá và so sánh định lượng Behavior Tree (Tick-based BT) với FSM

Sau khi đã xác nhận hai kiến trúc tương đương về tính đúng đắn ở tầng kịch bản đơn lẻ, nhóm tiến hành thực nghiệm mô phỏng quy mô lớn và phân tích định lượng theo đúng hệ thống chỉ số đã thiết lập ở Bảng 2.3. Toàn bộ dữ liệu thô (CSV) và biểu đồ (PNG) được lưu trữ trong thư mục `docs/benchmark/`.

#### 4.3.1. Thiết lập môi trường thực nghiệm và kiểm định tốc độ mô phỏng (1x vs. 3x)
Mỗi trận mô phỏng diễn ra trên bản đồ thật `Game.unity` với **8 nhân vật hoàn toàn là AI** (4 Chaser AI đấu 4 Runner AI, tắt màn hình mở thẻ vai trò `RoleReveal = 0s`, giữ nguyên giai đoạn chạy trước `HeadStart = 10s` và trận chính `Playing = 90s`). Để chạy hàng trăm trận đấu trong thời gian hợp lý, hệ thống tăng tốc thời gian mô phỏng lên `Time.timeScale = 3x` với trần tốc độ khung hình `120 FPS`.

Trước khi chạy bộ dữ liệu chính thức, nhóm thực hiện bước **kiểm định độ tin cậy của tốc độ $3\times$** bằng cách chạy 10 trận cặp đấu `bt_bt` ở tốc độ thực $1\times$ (`20261125-1101-speed-1x.csv`) và 10 trận ở tốc độ $3\times$ (`20261125-1108-speed-3x.csv`) rồi đối chiếu phân bố kết quả (Bảng 4.3).

*Bảng 4.3. Đối chiếu kết quả mô phỏng ở tốc độ thời gian $1\times$ và $3\times$ (cặp đấu `bt_bt`, $n = 10$ trận mỗi mức)*

| Chỉ số đo đạc | Tốc độ thực $1\times$ | Tốc độ tăng tốc $3\times$ | Độ lệch tương đối | Tiêu chuẩn chấp nhận |
| :--- | :---: | :---: | :---: | :--- |
| **Tỉ lệ thắng của phe Chaser (%)** | $100,0\%$ (10/10) | $100,0\%$ (10/10) | $0,0$ điểm % | $\le 20$ điểm % (**Đạt**) |
| **Trung vị thời gian bắt Runner cuối (`median last capture`)** | $21,22\text{ s}$ | $22,63\text{ s}$ | $+6,7\%$ | $\le 15\%$ (**Đạt**) |
| **Trung bình thời gian bắt Runner cuối (`mean last capture`)** | $26,66\text{ s}$ ($\text{sd } 17,80$) | $26,81\text{ s}$ ($\text{sd } 14,48$) | $+0,6\%$ ($+0,15\text{ s}$) | Khác biệt nằm sâu trong sai số chuẩn (**Đạt**) |
| **Thời lượng trận đấu trung bình (`mean duration`)** | $26,67\text{ s}$ | $26,85\text{ s}$ | $+0,7\%$ | Tương đồng phân bố (**Đạt**) |
| **Tần số quyết định thực tế của AI (`TickRateHz`)** | $8,0\text{ Hz}$ (mỗi 15 frames) | $8,0\text{ Hz}$ (mỗi 5 frames) | $0,0\%$ | Giữ nguyên chính xác $8,0\text{ Hz}$ (**Đạt**) |

Kết quả ở Bảng 4.3 chứng minh rằng ở giới hạn $120\text{ FPS}$, tốc độ $3\times$ vẫn duy trì chính xác tuyệt đối tần số quyết định $8,0\text{ Hz}$ (1 nhịp mỗi 5 frames) và cho thời gian bắt hết Runner trung bình lệch chỉ $0,15\text{s}$ ($+0,6\%$) so với tốc độ $1\times$. Do đó, tốc độ $3\times$ hoàn toàn đủ độ tin cậy vật lý để chạy thực nghiệm quy mô lớn.

#### 4.3.2. Đánh giá kết quả lối chơi và hiệu năng trên 240 trận mô phỏng 8 AI (Baseline và Extended)
Nhóm thực hiện hai đợt mô phỏng toàn diện, mỗi đợt gồm **120 trận đấu** (4 cặp đấu `<chaser>_<runner>` gồm `bt_bt`, `fsm_fsm`, `bt_fsm`, `fsm_bt` $\times$ 30 trận mỗi cặp với cùng danh sách hạt giống `seed`):
- **Đợt 1 – Trước mở rộng (`Baseline` – 120 trận, tệp `20261125-1110-full.csv`):** Chaser có 3 hành vi (*Bắn, Đuổi, Tuần tra*), Runner có 2 hành vi (*Chạy trốn, Đi dạo*).
- **Đợt 2 – Sau mở rộng (`Extended` – 120 trận, tệp `20261125-1217-full-extended.csv`) và Đợt 3 – Kiểm định sau tái cân bằng thông số (`Balanced Extended` – 40 trận, tệp `20261130-balanced-extended.csv`):** Chaser có thêm hành vi thứ 4 là *Lùng sục nơi mất dấu (`Search`)*, Runner có thêm hành vi thứ 3 là *Nấp sau vật cản (`Hide`)*.

##### a) So sánh kết quả lối chơi giữa BT và FSM sau mở rộng (120 trận Extended) và sau tái cân bằng (40 trận Balanced)
Bảng 4.4 cùng Hình 4.3 và Hình 4.4 trình bày kết quả thống kê của 120 trận đấu sau mở rộng và 40 trận kiểm định sau tái cân bằng, kèm khoảng tin cậy $95\%$ ($\pm 1,96 \times \text{SE}$ cho trung bình và khoảng tin cậy *Wilson score 95%* cho tỉ lệ phần trăm).

*Bảng 4.4. Kết quả thống kê 120 trận mô phỏng sau mở rộng (`Extended`) và 40 trận sau tái cân bằng (`Balanced Extended`)*

| Phân nhóm / Cặp đấu | Kiến trúc Bộ não | Tỉ lệ Chaser thắng % (Khoảng tin cậy Wilson 95%) | Số trận bắt đủ 4 Runner | Số Runner bị bắt trung bình | Thời gian bắt Runner cuối cùng (`last capture`, giây) | Thời gian bắt hết 4 Runner (`time to catch all`, giây) |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **I. Đợt Extended ($120\text{ trận}$)**<br>Gộp theo Phe Chaser ($n=60$) | **BT** ($n=60$) | $96,7\%$ ($88,6 - 99,1\%$) | $58 / 60$ | $3,97 / 4,0$ | $21,10 \pm 3,82\text{ s}$ | $21,64 \pm 3,88\text{ s}$ |
| | **FSM** ($n=60$) | $98,3\%$ ($91,1 - 99,7\%$) | $59 / 60$ | $3,98 / 4,0$ | $23,58 \pm 4,59\text{ s}$ | $23,51 \pm 4,66\text{ s}$ |
| Gộp theo Phe Runner ($n=60$) | **BT** ($n=60$) | $100,0\%$ ($94,0 - 100,0\%$) | $60 / 60$ | $4,00 / 4,0$ | $21,74 \pm 4,11\text{ s}$ | $21,74 \pm 4,11\text{ s}$ |
| | **FSM** ($n=60$) | $95,0\%$ ($86,3 - 98,3\%$) | $57 / 60$ | $3,95 / 4,0$ | $22,94 \pm 4,35\text{ s}$ | $23,47 \pm 4,49\text{ s}$ |
| Theo từng cặp đấu ($n = 30$) | `bt_bt` | $100,0\%$ ($88,6 - 100,0\%$) | $30 / 30$ | $4,00$ | $21,82 \pm 6,31\text{ s}$ | $21,82 \pm 6,31\text{ s}$ ($\text{sd } 17,64$) |
| | `fsm_fsm` | $96,7\%$ ($83,3 - 99,4\%$) | $29 / 30$ | $3,97$ | $25,08 \pm 7,52\text{ s}$ | $25,42 \pm 7,73\text{ s}$ ($\text{sd } 21,22$) |
| | `bt_fsm` | $93,3\%$ ($78,7 - 98,2\%$) | $28 / 30$ | $3,93$ | $20,38 \pm 4,36\text{ s}$ | $21,45 \pm 4,48\text{ s}$ ($\text{sd } 12,09$) |
| | `fsm_bt` | $100,0\%$ ($88,6 - 100,0\%$) | $30 / 30$ | $4,00$ | $21,66 \pm 5,38\text{ s}$ | $21,66 \pm 5,38\text{ s}$ ($\text{sd } 15,04$) |
| **II. Đợt Balanced ($40\text{ trận}$)**<br>Gộp theo Phe Chaser ($n=20$) | **BT** ($n=20$) | $95,0\%$ ($76,4 - 99,1\%$) | $19 / 20$ | $3,95 / 4,0$ | $40,66 \pm 8,65\text{ s}$ | **$41,65 \pm 8,88\text{ s}$** |
| | **FSM** ($n=20$) | $100,0\%$ ($83,9 - 100,0\%$) | $20 / 20$ | $4,00 / 4,0$ | $33,14 \pm 4,77\text{ s}$ | **$33,14 \pm 4,77\text{ s}$** |
| Gộp theo Phe Runner ($n=20$) | **BT** ($n=20$) | $95,0\%$ ($76,4 - 99,1\%$) | $19 / 20$ | $3,95 / 4,0$ | $38,81 \pm 8,03\text{ s}$ | **$39,70 \pm 8,26\text{ s}$** |
| | **FSM** ($n=20$) | $100,0\%$ ($83,9 - 100,0\%$) | $20 / 20$ | $4,00 / 4,0$ | $34,99 \pm 6,11\text{ s}$ | **$34,99 \pm 6,11\text{ s}$** |
| Theo từng cặp đấu ($n = 10$) | `bt_bt` | $90,0\%$ ($59,6 - 98,2\%$) | $9 / 10$ | $3,90$ | $38,30 \pm 15,02\text{ s}$ | $40,13 \pm 16,30\text{ s}$ ($\text{sd } 24,95$) |
| | `fsm_fsm` | $100,0\%$ ($72,2 - 100,0\%$) | $10 / 10$ | $4,00$ | $26,96 \pm 4,12\text{ s}$ | $26,96 \pm 4,12\text{ s}$ ($\text{sd } 6,64$) |
| | `bt_fsm` | $100,0\%$ ($72,2 - 100,0\%$) | $10 / 10$ | $4,00$ | $43,02 \pm 9,25\text{ s}$ | $43,02 \pm 9,25\text{ s}$ ($\text{sd } 14,92$) |
| | `fsm_bt` | $100,0\%$ ($72,2 - 100,0\%$) | $10 / 10$ | $4,00$ | $39,32 \pm 6,81\text{ s}$ | $39,32 \pm 6,81\text{ s}$ ($\text{sd } 10,99$) |

![Hình 4.3. Biểu đồ tỉ lệ thắng của phe Chaser qua 4 cặp đấu (bt_bt, fsm_fsm, bt_fsm, fsm_bt) kèm khoảng tin cậy Wilson 95%](benchmark/extended/win_rate.png)
*Hình 4.3. Biểu đồ tỉ lệ thắng của phe Chaser qua 4 cặp đấu (`bt_bt`, `fsm_fsm`, `bt_fsm`, `fsm_bt`) kèm khoảng tin cậy Wilson 95%*

![Hình 4.4. Biểu đồ hộp (Boxplot) phân bố thời gian bắt giữ Runner cuối cùng giữa các cặp đấu BT và FSM](benchmark/extended/capture_time_boxplot.png)
*Hình 4.4. Biểu đồ hộp (Boxplot) phân bố thời gian bắt giữ Runner cuối cùng giữa các cặp đấu BT và FSM*

**Nhận xét thống kê và giải thích hiện tượng chặn trần (*Ceiling Effect*):** Kiểm định chính xác Fisher hai phía (*Two-sided Fisher's exact test*) trên số trận thắng cho thấy: ở đợt 120 trận `Extended`, giữa Chaser BT ($58/60$) và Chaser FSM ($59/60$) có $p = 1,000$, giữa Runner BT ($60/60$) và Runner FSM ($57/60$) có $p = 0,244$; ở đợt 40 trận sau tái cân bằng (`Balanced Extended`), cả hai phía Chaser và Runner đều có $p = 1,000$ ($19/20$ so với $20/20$). Mặc dù chỉ số tỉ lệ thắng nhị phân của phe Chaser đạt mức cao ($90,0\% - 100\%$) do thời lượng trận đấu 90 giây đủ dài cho 4 Chaser vây bắt (tạo ra hiệu ứng trần – *ceiling effect*), nhưng chỉ số **thời gian bắt hết 4 Runner (`time to catch all`)** là một biến ngẫu nhiên liên tục hoàn toàn không bị chặn trần trên thang 90 giây. Việc khoảng tin cậy $95\%$ của thời gian bắt hết 4 Runner giữa BT và FSM giao thoa hoàn toàn ở cả trước tái cân bằng ($21,64 \pm 3,88\text{s}$ vs. $23,51 \pm 4,66\text{s}$) lẫn sau tái cân bằng ($41,65 \pm 8,88\text{s}$ vs. $33,14 \pm 4,77\text{s}$; phía Runner là $39,70 \pm 8,26\text{s}$ vs. $34,99 \pm 6,11\text{s}$, Hình 4.4), kết hợp cùng kết quả đạt tuyệt đối 10/10 kịch bản PlayMode có kiểm soát (`C1–C5`, `R1–R5`) và kiểm thử vét cạn $2^{N-1}$ tổ hợp trên `PriorityModel`, đã cung cấp đầy đủ cơ sở khoa học khẳng định: **Khi dùng chung hệ thống cảm biến và hàm hành động, hai kiến trúc Behavior Tree và FSM tạo ra chất lượng hành vi và kết quả trận đấu tương đương nhau về mặt thống kê.**

##### b) Minh chứng hiệu năng thực thi của Tick-based BT (8 Hz) và sự hoạt động của các hành vi mở rộng
Bảng 4.5 cùng Hình 4.5 và Hình 4.6 đối chiếu các chỉ số quyết định và tần suất chuyển hành vi giữa 120 trận trước mở rộng (`Baseline`) và 120 trận sau mở rộng (`Extended`).

*Bảng 4.5. So sánh các chỉ số hành vi và thời gian quyết định trước (`Baseline`) và sau khi mở rộng thêm hành vi mới (`Extended`)*

| Chỉ số đo đạc toàn đợt (120 trận mỗi đợt) | Trước mở rộng (`Baseline`) | Sau mở rộng (`Extended`) | Mức thay đổi (%) | Ý nghĩa thực nghiệm |
| :--- | :---: | :---: | :---: | :--- |
| **Tần suất đổi hành vi của Chaser (`switches/min`)** | $176,2\text{ lần/phút}$ | $192,1\text{ lần/phút}$ | **$+9,0\%$** | Tăng do Chaser chuyển vào nhánh `Search` mỗi khi mất dấu mục tiêu sau tường thay vì rơi thẳng về `Wander`. |
| **Tần suất đổi hành vi của Runner (`switches/min`)** | $44,8\text{ lần/phút}$ | $67,6\text{ lần/phút}$ | **$+50,9\%$** | Tăng mạnh do Runner liên tục luân chuyển linh hoạt giữa ẩn nấp sau vật cản (`Hide`) và chạy trốn (`Flee`). |
| **Thời gian quyết định trung bình mỗi tick của Chaser (`decide_ms`)** | $0,0099\text{ ms}$ | $0,0102\text{ ms}$ | $+3,0\%$ | Chỉ tốn **$\approx 10\text{ \mu s}$** mỗi nhịp quyết định cho cả cây hành vi và lệnh điều hướng. |
| **Thời gian quyết định trung bình mỗi tick của Runner (`decide_ms`)** | $0,0209\text{ ms}$ | $0,0238\text{ ms}$ *(và $0,033\text{ ms}$ sau tái cân bằng)* | $+13,9\%$ | Tăng nhẹ do nhánh `CanHide` quét 12 điểm `NavMesh` và bắn `Raycast` tìm chỗ nấp, nhưng vẫn **$< 0,035\text{ ms/tick}$**. |

![Hình 4.5. Biểu đồ thời gian thực thi trung bình mỗi nhịp quyết định (decide_ms) của Chaser và Runner trên hai kiến trúc BT và FSM](benchmark/extended/decide_ms.png)
*Hình 4.5. Biểu đồ thời gian thực thi trung bình mỗi nhịp quyết định (`decide_ms`) của Chaser và Runner trên hai kiến trúc BT và FSM*

![Hình 4.6. Biểu đồ tần suất chuyển đổi hành vi mỗi phút (switches/min) giữa các cặp đấu sau khi mở rộng hành vi](benchmark/extended/behaviour_changes.png)
*Hình 4.6. Biểu đồ tần suất chuyển đổi hành vi mỗi phút (`switches/min`) giữa các cặp đấu sau khi mở rộng hành vi*

Từ Bảng 4.5 và Hình 4.5, ta rút ra ba kết luận định lượng đắt giá:
1. **Bằng chứng trực tiếp các hành vi mới hoạt động tích cực trong trận:** Tần suất chuyển đổi hành vi của Runner tăng **$+50,9\%$** ($44,8 \to 67,6\text{ lần/phút}$ ở đợt Extended và lên tới **$75,2 - 90,7\text{ lần/phút}$** sau khi cân bằng lại bán kính đe dọa `threatRadius = 9m`) và của Chaser tăng **$+9,0\%$** ($176,2 \to 192,1\text{ lần/phút}$) chứng minh hai nhánh hành vi mới (`Hide` và `Search`) được kích hoạt thường xuyên trong các pha rượt đuổi qua chướng ngại vật.
2. **Tác động của đợt tái cân bằng thông số (`20261130-balanced-extended.csv`, $n = 40$ trận kiểm định ở $3\times$):** Khi nâng bán kính cảnh giác của Runner lên `threatRadius = 9m` (lớn hơn tầm bắn `shootRange = 6m`), tăng hồi chiêu súng lên `2,8s` và hạ tốc độ đạn trứng xuống `14,5 m/s`, **thời gian sống sót đến khi bắt được Runner cuối cùng (`caught all`) đã tăng gần gấp đôi**:
   - Với Chaser BT: tăng từ **$21,64 \pm 3,88\text{ s}$** lên **$41,65 \pm 8,88\text{ s}$** (tăng **$+92,5\%$** thời lượng giao tranh, nhiều ván kéo dài tới $63 - 90\text{ s}$ và đã xuất hiện ván `RunnersWin` sống sót hết 90 giây).
   - Với Chaser FSM: tăng từ **$23,51 \pm 4,66\text{ s}$** lên **$33,14 \pm 4,77\text{ s}$** (tăng **$+41,0\%$**).
   - Quan trọng nhất, kiểm định chính xác Fisher giữa BT và FSM sau khi cân bằng vẫn cho **$p = 1,000$** ở cả hai phía (Chaser BT $19/20$ vs. FSM $20/20$; Runner BT $19/20$ vs. FSM $20/20$), khẳng định **việc thay đổi các tham số cân bằng gameplay chỉ kéo dài thời lượng giao tranh đúng như mong đợi mà hoàn toàn không làm thay đổi tính tương đương hành vi giữa BT và FSM**.
3. **Hiệu năng siêu nhẹ của cơ chế Throttled Tick-based / Polling BT ($8\text{ Hz}$):** Thời gian thực thi trọn vẹn một nhịp `Decide(Blackboard)` (bao gồm cả việc duyệt cây từ gốc `Root.Tick(bb)` và gọi các hàm tìm điểm `NavMesh`, bắn tia `Raycast` kiểm tra chỗ nấp) chỉ mất trung bình **$0,0098 - 0,0102\text{ ms}$** đối với Chaser và **$0,0238 - 0,033\text{ ms}$** ($< 0,035\text{ ms/tick}$) đối với Runner. Ở tần số $8\text{ Hz}$, tổng thời gian CPU mà cả 8 NPC (4 Chaser + 4 Runner) tiêu tốn trong **một giây trọn vẹn** chỉ là:
   $$T_{\text{CPU/sec}} = 8\text{ Hz} \times (4 \times 0,0102\text{ ms} + 4 \times 0,0238\text{ ms}) \approx 1,09\text{ ms/giây} \quad (\text{và } \approx 1,39\text{ ms/giây sau tái cân bằng}, \approx 0,11\% - 0,14\% \text{ thời gian CPU})$$
   Con số thực nghiệm này khẳng định lựa chọn **Throttled Tick-based / Polling BT ($8\text{ Hz}$)** của đề tài là hoàn toàn tối ưu: hệ thống đạt hiệu năng cực nhẹ mà không cần tới sự phức tạp của Event-Driven BT.

#### 4.3.3. Đánh giá định lượng chi phí mở rộng hành vi mới (Cost of Extension)
Nếu kết quả trận đấu và thời gian thực thi trong trận của BT và FSM là tương đương nhau, thì **đâu là sự khác biệt thực sự giữa hai kiến trúc?** Câu trả lời nằm ở **Chi phí mở rộng (*Cost of Extension*)** khi trò chơi phát triển thêm tính năng mới. Bảng 4.6 trình bày số đo trích xuất từ 4 commit mở rộng độc lập trong `docs/benchmark/extension-diffs.txt` và `static-metrics.csv`.

*Bảng 4.6. Chi phí định lượng khi mở rộng thêm 1 hành vi mới (Cost of Extension) giữa Behavior Tree và FSM*

| Bộ não được nâng cấp | Hành vi thêm mới | Thay đổi kích thước cấu trúc (Trước $\rightarrow$ Sau) | Số dòng chèn thô (`git diff --stat`) | Số dòng mã thực thêm mới (`LOC`) | Số dòng khai báo trên `Blackboard` | Tổng `LOC` của lớp bộ não sau mở rộng |
| :--- | :--- | :--- | :---: | :---: | :---: | :---: |
| **`ChaserAIBrain` (BT)** | `+ Search` *(Lùng sục)* | $8 \to 9\text{ nodes}$ (**$+1\text{ node}$**) | $+76$ | $+55\text{ LOC}$ | $5\text{ LOC}$ | **$69\text{ LOC}$** |
| **`ChaserFsmBrain` (FSM)** | `+ Search` *(Lùng sục)* | $6 \to 11\text{ transitions}$ (**$+5\text{ transitions}$**) | $+76$ | $+54\text{ LOC}$ | $0\text{ LOC}$ | **$81\text{ LOC}$** |
| **`RunnerAIBrain` (BT)** | `+ Hide` *(Ẩn nấp)* | $5 \to 9\text{ nodes}$ (**$+4\text{ nodes}$**) | $+39$ | **$+24\text{ LOC}$** | $1\text{ LOC}$ | **$46\text{ LOC}$** |
| **`RunnerFsmBrain` (FSM)** | `+ Hide` *(Ẩn nấp)* | $2 \to 6\text{ transitions}$ (**$+4\text{ transitions}$**) | $+68$ | **$+46\text{ LOC}$** | $0\text{ LOC}$ | **$74\text{ LOC}$** |

Số liệu thực nghiệm ở Bảng 4.6 làm sáng tỏ 3 phát hiện cốt lõi:
1. **Sự chênh lệch về mức độ phình to cấu trúc:** Khi thêm hành vi `Search` cho Chaser, cấu trúc cây của `ChaserAIBrain` chỉ tăng thêm đúng **1 nút duy nhất** (`new ActionNode(SearchBranch)` chèn vào `Selector`, từ $8 \to 9$ nút, tăng $+12,5\%$). Ngược lại, bảng chuyển tiếp của `ChaserFsmBrain` phải tăng thêm tới **5 chuyển tiếp mới** (từ $6 \to 11$ chuyển tiếp, tăng **$+83,3\%$**), vì người lập trình phải nối dây từ các trạng thái cũ (`Chase`, `Shoot`) đi vào `Search` và từ `Search` đi ra mọi trạng thái khác (`Shoot`, `Chase`, `Wander`).
2. **Chi phí dòng mã nguồn (`LOC`) khi mở rộng Runner:** Với hành vi `Hide` của Runner, phiên bản Behavior Tree chỉ cần thêm **$+24\text{ LOC}$** (tổng dung lượng lớp `RunnerAIBrain` là **$46\text{ LOC}$**), trong khi phiên bản FSM phải thêm tới **$+46\text{ LOC}$** — gần gấp đôi (tổng dung lượng lớp `RunnerFsmBrain` là **$74\text{ LOC}$**, dài hơn BT tới **$60,9\%$**).
3. **Sự đánh đổi về nơi lưu trữ bộ nhớ trạng thái:** Đúng như phân tích lý thuyết ở Phần 2, vì cây BT duyệt lại từ gốc mỗi tick nên 5 trường nhớ của `Search` và `Hide` (`ChaserHadTarget`, `SearchStartedAt`, `SearchPoints`, `SearchIndex`, `CoverPoint` — tổng cộng $6\text{ LOC}$) phải đặt trên `Blackboard`, trong khi FSM đóng gói các biến này vào bên trong lớp `SearchState` và `HideState`.

#### 4.3.4. Đánh giá độ phức tạp cấu trúc và chi phí chọn nhánh theo quy mô hành vi ($N = 2\dots 10$)
Để chứng minh quy luật tăng trưởng khi số lượng hành vi của NPC tiếp tục tăng lên trong các dự án quy mô lớn, nhóm chạy bộ công cụ phân tích `PriorityModel` cho $N = 2\dots 10$ hành vi ưu tiên trên cả 4 mô hình (`BT`, `FSM pure`, `FSM ordered`, `FSM any-state`). Kết quả trích xuất từ `docs/benchmark/extended/scaling.csv` và `static-metrics.csv` được trình bày tại Bảng 4.7, Bảng 4.8 cùng Hình 4.7 và Hình 4.8.

*Bảng 4.7. Kích thước cấu trúc và chi phí thời gian chọn nhánh (`ns/tick`) theo số lượng hành vi $N = 2\dots 10$ trên `PriorityModel`*

| Số hành vi $N$ | Số Node của BT ($3N - 1$) | Số Chuyển tiếp FSM thuần & có thứ tự ($N(N - 1)$) | Số Chuyển tiếp FSM Any-State ($N$) | Thời gian chọn nhánh BT (`ns/tick`) | Thời gian chọn nhánh FSM thuần (`ns/tick`) | Thời gian chọn nhánh FSM có thứ tự (`ns/tick`) | Thời gian chọn nhánh FSM Any-State (`ns/tick`) |
| :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| **2** | $5$ | $2$ | $2$ | **$40,7\text{ ns}$** | $159,9\text{ ns}$ | $153,2\text{ ns}$ | $157,8\text{ ns}$ |
| **3** | $8$ | $6$ | $3$ | **$60,2\text{ ns}$** | $178,9\text{ ns}$ | $174,5\text{ ns}$ | $149,2\text{ ns}$ |
| **4** | $11$ | $12$ | $4$ | **$78,2\text{ ns}$** | $236,9\text{ ns}$ | $240,3\text{ ns}$ | $175,1\text{ ns}$ |
| **5** | $14$ | $20$ | $5$ | **$97,8\text{ ns}$** | $294,7\text{ ns}$ | $429,6\text{ ns}$ | $201,3\text{ ns}$ |
| **6** | $17$ | $30$ | $6$ | **$125,4\text{ ns}$** | $368,2\text{ ns}$ | $361,6\text{ ns}$ | $222,3\text{ ns}$ |
| **7** | $20$ | $42$ | $7$ | **$130,0\text{ ns}$** | $446,0\text{ ns}$ | $433,4\text{ ns}$ | $241,1\text{ ns}$ |
| **8** | $23$ | $56$ | $8$ | **$149,5\text{ ns}$** | $513,9\text{ ns}$ | $502,5\text{ ns}$ | $260,8\text{ ns}$ |
| **9** | $26$ | $72$ | $9$ | **$166,3\text{ ns}$** | $579,1\text{ ns}$ | $565,4\text{ ns}$ | $273,4\text{ ns}$ |
| **10** | **$29$** | **$90$** | **$10$** | **$171,4\text{ ns}$** | **$660,2\text{ ns}$** | **$651,5\text{ ns}$** | **$292,7\text{ ns}$** |

![Hình 4.7. Biểu đồ tốc độ tăng trưởng kích thước cấu trúc: Số Node của BT tăng tuyến tính 3N - 1 so với số Chuyển tiếp của FSM tăng bậc hai N(N - 1) khi số hành vi tăng từ N = 2 đến N = 10](benchmark/extended/scaling.png)
*Hình 4.7. Biểu đồ tốc độ tăng trưởng kích thước cấu trúc: Số Node của BT tăng tuyến tính $3N - 1$ so với số Chuyển tiếp của FSM tăng bậc hai $N(N - 1)$ khi số hành vi tăng từ $N = 2$ đến $N = 10$*

![Hình 4.8. Biểu đồ chi phí thời gian chọn nhánh (ns/tick) theo số lượng hành vi N = 2..10 của 4 mô hình: BT, FSM pure, FSM ordered và FSM any-state](benchmark/extended/selection_cost.png)
*Hình 4.8. Biểu đồ chi phí thời gian chọn nhánh (`ns/tick`) theo số lượng hành vi $N = 2\dots 10$ của 4 mô hình: `BT`, `FSM pure`, `FSM ordered` và `FSM any-state`*

*Bảng 4.8. Số liệu mã nguồn tĩnh (Static Metrics) của toàn bộ phân hệ AI trong dự án*

| Tệp mã nguồn | Phe / Phạm vi | Kiến trúc | Số Node BT | Số Trạng thái FSM | Số Chuyển tiếp FSM | Số dòng mã thực (`LOC`) |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| `ChaserAIBrain.cs` | Chaser | **Behavior Tree** | **$9$** | — | — | **$69\text{ LOC}$** |
| `ChaserFsmBrain.cs` | Chaser | **FSM** | — | $4$ | **$11$** | **$81\text{ LOC}$** |
| `RunnerAIBrain.cs` | Runner | **Behavior Tree** | **$9$** | — | — | **$46\text{ LOC}$** |
| `RunnerFsmBrain.cs` | Runner | **FSM** | — | $3$ | **$6$** | **$74\text{ LOC}$** |
| `AIBrain.cs` | Dùng chung | Host ($8\text{ Hz}$) | — | — | — | $77\text{ LOC}$ |
| `Blackboard.cs` | Dùng chung | Bộ nhớ ngữ cảnh | — | — | — | $28\text{ LOC}$ *(5 trường riêng cho BT)* |
| `AIActions.cs` | Dùng chung | Hành động chung | — | — | — | $87\text{ LOC}$ |
| `ChaserActions.cs` | Dùng chung | Hành động Chaser | — | — | — | $93\text{ LOC}$ |
| `RunnerActions.cs` | Dùng chung | Hành động Runner | — | — | — | $181\text{ LOC}$ |

#### 4.3.5. Nhận xét chung
Từ toàn bộ bộ dữ liệu thực nghiệm ở Bảng 4.4 – 4.8 và Hình 4.3 – 4.8, đề tài đúc kết ba kết luận khoa học cốt lõi:
1. **Về độ phức tạp cấu trúc:** Khi số lượng hành vi $N$ tăng từ $2$ lên $10$, số nút của Behavior Tree chỉ tăng tuyến tính từ $5$ lên **$29$ nút** ($3N - 1$), trong khi số chuyển tiếp của FSM thuần tăng vọt theo hàm bậc hai từ $2$ lên tới **$90$ chuyển tiếp** ($N(N - 1)$, Hình 4.7). Việc quản lý 90 cung chuyển tiếp bằng tay trong một tệp mã nguồn là nguyên nhân trực tiếp dẫn tới lỗi bảo trì trong các dự án game lớn.
2. **Về chi phí CPU chọn nhánh (`Selection Cost`):** Trên toàn dải $N = 2\dots 10$, thời gian duyệt cây của **Tick-based BT** ($40,7\text{ ns} \to 171,4\text{ ns}$) luôn nhanh hơn từ **3,5 đến 3,8 lần** so với cả `FSM pure` ($159,9\text{ ns} \to 660,2\text{ ns}$) lẫn `FSM ordered` ($153,2\text{ ns} \to 651,5\text{ ns}$, Hình 4.8). Thực nghiệm so sánh giữa `FSM pure` và `FSM ordered` chứng minh rằng sự chậm hơn của FSM không phải do cách viết biểu thức điều kiện dài hay ngắn, mà do `StateMachine.Tick` buộc phải quét qua danh sách phẳng gồm $N(N - 1) = 90$ dòng chuyển tiếp để so khớp `t.From == Current` ở mỗi nhịp tick.
3. **Về kiến trúc tổng thể:** Thư viện hành động và khung điều khiển dùng chung chiếm **$466\text{ LOC}$**, trong khi mỗi lớp bộ não chỉ chiếm từ **$46 - 81\text{ LOC}$** (Bảng 4.8). Điều này chứng minh thiết kế tách biệt tầng ra quyết định khỏi tầng hành động và thân xác (`Brain – Body`) của đề tài là hoàn toàn chuẩn xác.

---

### 4.4. Đánh giá theo mục tiêu nghiên cứu

Bảng 4.9 đối chiếu các kết quả đạt được của đề tài với năm mục tiêu nghiên cứu đã đề ra ở Lời mở đầu.

*Bảng 4.9. Đánh giá mức độ đạt được của các mục tiêu nghiên cứu*

| Mục tiêu nghiên cứu | Kết quả thực hiện và Minh chứng | Mức độ đạt |
| :--- | :--- | :---: |
| **1. Xây dựng hoàn chỉnh game đuổi bắt 3D bất đối xứng 4v4 (*ChaseGame*) làm môi trường thực nghiệm** | Hoàn thành trọn vẹn vòng lặp từ `Menu Scene` $\rightarrow$ Mở thẻ `Role Reveal` $\rightarrow$ `Head-Start` 10s (`3-2-1-READY!`) $\rightarrow$ Trận chính 90s $\rightarrow$ `MatchEndView`; đầy đủ bản đồ 3D đã bake `NavMesh`, 3 kỹ năng và lồng giam vật lý `Cage`. | **Đạt** |
| **2. Thiết kế kiến trúc thích ứng hai tầng: Tách biệt Brain – Body và cơ chế Hybrid Movement** | Một Prefab nhân vật duy nhất (`Character` + `CharacterMovement`) vận hành mượt mà cho cả `PlayerBrain` (`Mode.Direction`), NPC BT/FSM và phân thân `Decoy` (`Mode.Agent`); vượt qua toàn bộ Unit Test và PlayMode Test. | **Đạt** |
| **3. Xây dựng lõi Tick-based / Polling BT ($8\text{ Hz}$ lệch pha), Blackboard và cảm biến Sensor chống giật trạng thái** | Gói `ChaseGame.AI.BehaviourTree` thuần C# kết hợp `AIBrain` ($8\text{ Hz}$ lệch pha ngẫu nhiên) chỉ tốn $< 0,035\text{ ms/tick}$; cảm biến `Sensor` kiểm tra LOS xuyên đồng đội, khóa mục tiêu `Stickiness` ($0,64$) và `Flee Hysteresis` ($1,35\times$, ngưỡng $9,0\text{m} / 12,15\text{m}$). | **Đạt** |
| **4. Thiết kế cây hành vi chiến thuật cho hai phe Chaser & Runner** | Hoàn thiện `ChaserAIBrain` (9 nodes: *Bắn $\succ$ Đuổi + Tăng tốc $\succ$ Lùng sục 4 điểm khi mất dấu $\succ$ Tuần tra*) và `RunnerAIBrain` (9 nodes: *Nấp sau tường khuất tầm nhìn $\succ$ Chạy trốn 7 góc + Tăng tốc/Phân thân $\succ$ Đi dạo*). | **Đạt** |
| **5. Thực nghiệm đối chứng định tính & định lượng giữa Behavior Tree và FSM** | Xây dựng song song `ChaserFsmBrain` & `RunnerFsmBrain` đạt 10/10 kịch bản PlayMode; hoàn thành 240 trận mô phỏng (Baseline & Extended) + 40 trận kiểm định tái cân bằng, đo chi phí mở rộng (`git diff` / `LOC`) và chuỗi tăng dần `PriorityModel` ($N=2..10$) kèm 6 biểu đồ thống kê. | **Đạt** |

---

### 4.5. Hạn chế và hướng phát triển

Bên cạnh các kết quả đã hoàn thành và kiểm chứng, hệ thống hiện tại vẫn còn một số giới hạn kỹ thuật cần được ghi nhận trung thực để định hướng phát triển tiếp theo (Bảng 4.10).

*Bảng 4.10. Tổng hợp hạn chế hiện tại và hướng phát triển theo mức độ ưu tiên*

| Hạn chế hiện tại | Biểu hiện cụ thể trong hệ thống | Hướng phát triển đề xuất | Mức ưu tiên |
| :--- | :--- | :--- | :---: |
| **1. Tỉ lệ thắng trong mô phỏng 8 AI vẫn nghiêng về phe Chaser dù đã kéo dài thời lượng giao tranh gấp đôi** | Sau đợt tái cân bằng (`shootRange = 6m`, `cooldown = 2,8s`, `threatRadius = 9m`), thời gian bắt hết Runner đã tăng gần gấp đôi ($\approx 22\text{s} \to 41,7\text{s}$) và đã xuất hiện ván `RunnersWin` sống sót đủ 90s, nhưng phe Chaser vẫn thắng $90\% - 100\%$ khi đấu đủ 90s. | Bổ sung thêm các cụm vật cản che tầm nhìn ở khu vực trung tâm bản đồ và thêm hệ thống vật phẩm hỗ trợ rải trên map (như bẫy làm chậm Chaser, khiên chắn trứng) để tăng cơ hội sống sót cuối trận cho Runner. | **Cao** |
| **2. Các NPC Chaser chưa có cơ chế phân vùng tuần tra đa tác tử** | Mỗi Chaser tự chọn điểm đi tuần `Wander` độc lập nên đôi khi 2–3 Chaser cùng tuần tra trùng vào một khu vực trên bản đồ. | Xây dựng bộ điều phối phân vùng bản đồ (*Sector Patrol Coordinator*) ghi tọa độ vùng ưu tiên vào `Blackboard` để 4 Chaser chia đều 4 góc bản đồ khi không thấy mục tiêu. | **Cao** |
| **3. Bộ nhớ trạng thái của Tick-based BT đặt chung trên `Blackboard`** | 5 trường nhớ của riêng hành vi `Search` và `Hide` (`SearchStartedAt`, `SearchPoints`, `CoverPoint`...) phải khai báo trên lớp `Blackboard` dùng chung. | Tách `Blackboard` thành phần nhận thức chung (`PerceptionBlackboard`) và các túi trạng thái theo từng nhánh hành vi (`SearchMemory`, `CoverMemory`) để tăng tính đóng gói khi cây có trên 20 nhánh. | **Trung bình** |
| **4. Chưa có hệ thống vật phẩm nhặt trên bản đồ và âm thanh trận đấu** | Hiện tại hai phe chỉ sử dụng bộ kỹ năng gắn sẵn trên Prefab; phản hồi trận đấu chủ yếu qua hình ảnh, hoạt ảnh và giao diện HUD. | Bổ sung `ItemSpawner` rải vật phẩm trên `NavMesh` kèm nhánh BT `PickupItem` cho Runner khi an toàn, đồng thời tích hợp nhạc nền và hiệu ứng âm thanh (SFX) bắn trứng, sập lồng, đếm ngược. | **Trung bình** |
| **5. Kiểm thử hiệu năng mới thực hiện trên máy tính và mô phỏng AI** | Chưa đo đạc mức tiêu thụ pin, nhiệt độ và trải nghiệm cảm ứng của người chơi thật trên nhiều dòng điện thoại Android / iOS cấu hình thấp. | Đóng gói bản build di động (`.apk` / `.ipa`), tổ chức phiên chơi thử (*playtest*) với người chơi thật để tinh chỉnh độ nhạy `CameraLookTouchPad` và góc hỗ trợ ngắm `Aim Assist`. | **Thấp** |

---

### 4.6. Tiểu kết chương

Phần 4 đã trình bày toàn bộ kết quả kiểm thử và thực nghiệm của đề tài. Hệ thống kiểm thử tự động trong EditMode và 10 kịch bản tình huống trong PlayMode (`C1–C5`, `R1–R5`) đã xác nhận tính đúng đắn 100% của cả hai kiến trúc Behavior Tree và FSM. Trên nền tảng 240 trận đấu mô phỏng 8 AI (cùng 40 trận kiểm định tái cân bằng thông số) và chuỗi mô hình `PriorityModel` ($N = 2\dots 10$), các số liệu định lượng và 6 biểu đồ thống kê đã chứng minh: (1) cơ chế **Throttled Tick-based / Polling BT ($8\text{ Hz}$)** đạt hiệu năng siêu nhẹ ($< 0,035\text{ ms/tick}$, tổng 8 NPC chỉ tốn $\approx 1,1 - 1,4\text{ ms}$ mỗi giây); (2) BT và FSM đạt kết quả lối chơi tương đương nhau về mặt thống kê ($p > 0,24$, và đạt $p = 1,000$ sau tái cân bằng); nhưng (3) **Behavior Tree vượt trội hoàn toàn về độ phức tạp cấu trúc tuyến tính $\mathcal{O}(N)$ ($3N - 1$ nodes so với $N(N - 1)$ transitions của FSM), tốc độ chọn nhánh nhanh gấp ~3,8 lần ($171,4\text{ ns}$ so với $660,2\text{ ns}$ ở $N = 10$) và chi phí mở rộng hành vi mới thấp hơn rõ rệt**.

---

## KẾT LUẬN

Đề tài **“Nghiên cứu Behavior Tree thích ứng cho điều khiển hành vi NPC trong game đuổi bắt”** đã đi trọn vẹn quy trình từ nghiên cứu cơ sở lý thuyết, phân loại các biến thể kỹ thuật và thiết lập khung so sánh định tính – định lượng, cho đến thiết kế, cài đặt sản phẩm game 3D hoàn chỉnh và kiểm định thực nghiệm bằng số liệu thống kê. Phần này tổng kết những kết quả chính, đóng góp khoa học – thực tiễn, hạn chế và hướng phát triển của đề tài.

### 1. Kết quả đạt được

1. **Về mặt lý thuyết và phương pháp luận:** Đề tài đã hệ thống hóa 4 tiêu chí phân loại các biến thể kỹ thuật của Behavior Tree (cơ chế thực thi, logic chọn nhánh, kiến trúc bộ nhớ, cấu trúc đồ thị), làm rõ bản chất và sự đánh đổi giữa **Tick-based / Polling BT** với **Event-Driven BT**, cũng như giữa **Behavior Tree** với **Finite State Machine**. Từ đặc trưng dữ liệu không gian 3D biến thiên liên tục của thể loại game đuổi bắt quy mô 4v4, đề tài đã luận giải và lựa chọn mô hình **Pure Behavior Tree vận hành theo cơ chế Throttled Tick-based / Polling BT ($8\text{ Hz}$) lệch pha ngẫu nhiên, kết hợp Priority / Deterministic Logic và Stateless Delegate Nodes trên bộ nhớ `Blackboard`**.
2. **Về mặt phát triển sản phẩm game thực nghiệm:** Nhóm đã xây dựng hoàn chỉnh tựa game đuổi bắt 3D bất đối xứng **ChaseGame** trên Unity 6 (URP) với kiến trúc tách biệt **Brain – Body** lắp ráp qua **VContainer DI** và cơ chế di chuyển lai **Hybrid Movement** (`Mode.Direction` và `Mode.Agent`). Trò chơi có đầy đủ bản đồ 3D đã bake `NavMesh`, điều khiển cảm ứng đa điểm kèm Camera Orbit chống xuyên tường, 3 kỹ năng chiến thuật (`Gun`/`EggProjectile`, `SpeedBoost`, phân thân AI độc lập `Decoy`/`DecoyLure`), hệ thống lồng giam vật lý tại chỗ (`JailService`, `Cage`), vòng đời trận đấu 4 giai đoạn (`RoleReveal`, `HeadStart` 10s, `Playing` 90s, `Ended`) và bộ giao diện HUD/Menu hoàn chỉnh.
3. **Về mặt thuật toán nhận thức và hành vi NPC:** Đề tài đã giải quyết triệt để các hiện tượng bất ổn định thường gặp của Game AI thông qua thuật toán kiểm tra đường nhìn thẳng `Raycast` xuyên đồng đội (`bodyClearance = 0,45m`), thuật toán khóa mục tiêu có độ bám dính (`StickinessSqrBias = 0,64`, `RetainRadius = 1,15x`), cơ chế trễ hai ngưỡng chạy trốn (`Flee Hysteresis` $9,0\text{m} / 12,15\text{m}$), thuật toán quét 7 góc thoát hiểm trên `NavMesh`, quét 12 hướng tìm điểm ẩn nấp sau vật cản (`TryFindCoverPoint`, bán kính $10\text{m}$), quét 4 điểm lùng sục nơi mất dấu (`SearchBranch`) và đi tuần có quán tính hướng nhìn ($\pm 95^\circ$).
4. **Về mặt kiểm chứng và thực nghiệm định lượng:** Toàn bộ hệ thống vượt qua 100% các bài kiểm thử đơn vị EditMode và 10 kịch bản tình huống PlayMode (`C1–C5`, `R1–R5`). Qua 240 trận đấu mô phỏng 8 AI (cùng 40 trận kiểm định tái cân bằng) và mô hình chuỗi tăng dần `PriorityModel` ($N = 2\dots 10$), đề tài đã chứng minh bằng số đo thực tế rằng trong khi BT và FSM cho kết quả trận đấu tương đương nhau, BT giữ kích thước cấu trúc tăng tuyến tính $3N - 1$ (29 nodes ở $N = 10$ so với 90 transitions của FSM), duyệt chọn nhánh nhanh gấp ~3,8 lần ($171,4\text{ ns}$ so với $660,2\text{ ns}$), dung lượng mã nguồn lớp bộ não ngắn gọn hơn tới $38\%$ và chỉ cần chèn thêm 1 nút duy nhất khi mở rộng hành vi `Search` cho Chaser (so với 5 cung chuyển tiếp mới ở FSM).

### 2. Đóng góp của đề tài

- **Một bộ khung (*framework*) Tick-based Behavior Tree thuần C# nhẹ, minh bạch và hiệu năng cao:** Không phụ thuộc vào `MonoBehaviour` hay plugin bên thứ ba, sử dụng hàm ủy quyền (`Func<Blackboard, ...>`) giúp khai báo cây hành vi trực quan ngay trong mã nguồn, hoàn toàn không phát sinh rác bộ nhớ mỗi nhịp tick và chỉ tiêu tốn dưới $0,035\text{ ms}$ cho mỗi lần ra quyết định.
- **Một mẫu kiến trúc thực thể thích ứng kép (*Brain – Body* kết hợp *Hybrid Movement*):** Cho phép tái sử dụng cùng một Prefab nhân vật duy nhất cho cả người chơi điều khiển trực tiếp, NPC điều khiển bằng các kiến trúc AI khác nhau và các bản sao phân thân sinh ra động ngay trong trận đấu.
- **Một phương pháp luận và bộ công cụ thực nghiệm đối chứng AI bài bản:** Kết hợp kiểm thử kịch bản tương đương (PlayMode), đo chi phí mở rộng qua từng commit (`git diff` / `LOC`), mô phỏng trận đấu đa tác tử ở tốc độ tăng tốc có kiểm định ($3\times$) và khảo sát quy mô tổng hợp (`PriorityModel`), cung cấp số liệu và biểu đồ minh chứng khách quan thay vì chỉ nhận xét định tính.

### 3. Hạn chế

- Mặc dù đợt tái cân bằng thông số (`shootRange = 6m`, `cooldown = 2,8s`, `threatRadius = 9m`, `coverSearchRadius = 10m`) đã giúp kéo dài thời gian sống sót trung bình của phe Runner lên gần gấp đôi ($\approx 22\text{s} \to 41,7\text{s}$) và xuất hiện các ván `RunnersWin` sống sót trọn vẹn 90 giây, tỉ lệ thắng chung cuộc trong mô phỏng 8 AI vẫn nghiêng về phe Đi săn (`Chaser` thắng $90\% - 100\%$) do thời lượng trận đấu 90 giây đủ dài để 4 Chaser vây bắt trên diện tích bản đồ hiện tại.
- Các NPC phe Đi săn hiện ra quyết định hoàn toàn độc lập dựa trên cảm biến cá nhân, chưa có bộ điều phối phân chia khu vực tuần tra (*team-level patrol coordination*) nên đôi khi tuần tra trùng khu vực của nhau.
- Do đặc thù của cơ chế **Tick-based / Polling BT** duyệt lại từ gốc mỗi nhịp và giữ các nút hoàn toàn phi trạng thái (*Stateless*), các biến nhớ kéo dài qua nhiều nhịp tick phải đặt trên đối tượng `Blackboard` thay vì đóng gói kín bên trong từng lớp trạng thái như FSM.

### 4. Hướng phát triển

1. **Mở rộng thiết kế địa hình bản đồ và hệ thống vật phẩm hỗ trợ (*Map & Item Ecosystem*):** Bổ sung thêm các cụm chướng ngại vật che tầm nhìn ở khu vực trung tâm bản đồ và phát triển hệ thống vật phẩm hỗ trợ rải trên `NavMesh` (`ItemSpawner` như bẫy làm chậm Chaser, khiên chắn đạn trứng, vật phẩm tăng tốc tức thời) kèm nhánh BT `PickupItem` để tăng cơ hội sống sót cuối trận cho phe Runner.
2. **Phối hợp đa tác tử ở tầng đội hình (*Multi-Agent Coordination*):** Xây dựng dịch vụ phân vùng bản đồ để 4 NPC Chaser tự động chia nhau tuần tra và bao vây các góc bản đồ khác nhau, đồng thời chia sẻ vị trí nhìn thấy mục tiêu lần cuối cho đồng đội ở gần.
3. **Nâng cấp kiến trúc bộ nhớ `Blackboard` phân vùng:** Tách các trường trạng thái nhớ riêng của từng hành vi trên `Blackboard` thành các mô-đun bộ nhớ con (*Sub-Blackboards / Memory Scopes*) để vừa giữ được tính phi trạng thái của các nút BT, vừa đạt được tính đóng gói dữ liệu tương đương với các lớp trạng thái trong FSM.
4. **Thử nghiệm với người chơi thật trên thiết bị di động:** Đóng gói bản build trên các thiết bị Android/iOS thực tế và tổ chức chơi thử nghiệm để thu thập phản hồi về cảm giác điều khiển cũng như mức độ "thông minh" cảm nhận được từ các NPC.

---

## TÀI LIỆU THAM KHẢO

[1] Millington, I., & Funge, J. (2019). *Artificial Intelligence for Games* (3rd ed.). CRC Press, Taylor & Francis Group.

[2] Colledanchise, M., & Ögren, P. (2018). *Behavior Trees in Robotics and AI: An Introduction*. CRC Press. DOI: 10.1201/9780429489105.

[3] Yannakakis, G. N., & Togelius, J. (2018). *Artificial Intelligence and Games*. Springer International Publishing. DOI: 10.1007/978-3-319-63519-4.

[4] Reynolds, C. W. (1999). Steering Behaviors For Autonomous Characters. *Proceedings of the Game Developers Conference (GDC 1999)*, San Jose, California, 763–782.

[5] Isla, D. (2005). Handling Complexity in the Halo 2 AI. *Proceedings of the Game Developers Conference (GDC 2005)*.

[6] Champandard, A. J. (2007). Understanding Behavior Trees in Game AI. *AIGameDev.com Technical Articles*.

[7] Rabin, S. (Ed.). (2013). *Game AI Pro: Collected Wisdom of Game AI Professionals*. CRC Press.

[8] Rabin, S. (Ed.). (2015). *Game AI Pro 2: Collected Wisdom of Game AI Professionals*. CRC Press.

[9] van den Berg, J., Lin, M., & Manocha, D. (2008). Reciprocal Velocity Obstacles for real-time multi-agent navigation. *2008 IEEE International Conference on Robotics and Automation (ICRA)*, 1928–1935. DOI: 10.1109/ROBOT.2008.4543489.

[10] Snook, G. (2000). Simplified 3D Movement and Pathfinding Using Navigation Meshes. In M. DeLoura (Ed.), *Game Programming Gems* (pp. 288–304). Charles River Media.

[11] Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). *Design Patterns: Elements of Reusable Object-Oriented Software*. Addison-Wesley Professional.

[12] Unity Technologies. (2025). *Unity 6 Documentation: AI Navigation (NavMesh) and Universal Render Pipeline (URP)*. Truy cập từ https://docs.unity3d.com/.
