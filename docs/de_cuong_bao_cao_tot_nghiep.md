# ĐỀ CƯƠNG & KHUNG SO SÁNH TRỰC QUAN BÁO CÁO TỔNG ĐỒ ÁN TỐT NGHIỆP (CHUẨN PTIT)

Tài liệu này xây dựng **cây mục lục tổng thể**, **hệ thống tiêu chí so sánh Định tính & Định lượng kèm sơ đồ/biểu đồ trực quan**, và **bảng đối chiếu các phần cần bổ sung** cho quyển Báo cáo tổng Đồ án tốt nghiệp của dự án **ChaseGame** (theo mẫu Khoa Đa phương tiện – Học viện Công nghệ Bưu chính Viễn thông).

---

## I. LÀM RÕ ĐỀ TÀI ĐỒ ÁN & ĐỊNH VỊ TRỌNG TÂM NGHIÊN CỨU

- **Tên đề tài chuẩn hóa:** *“Nghiên cứu Behavior Tree thích ứng cho điều khiển hành vi NPC trong game đuổi bắt”* (hoặc *“Nghiên cứu và xây dựng hệ thống điều khiển hành vi NPC dựa trên Behavior Tree cho tựa game đuổi bắt 3D”*).
- **Hai trụ cột của báo cáo (tương ứng cấu trúc bài mẫu):**
  1. **Trụ cột nghiên cứu khoa học / kỹ thuật cốt lõi (Phần 2 & Mục 3.2, 4.3):** Nghiên cứu kiến trúc **Behavior Tree (BT)** theo cơ chế thực thi **Tick-based / Polling BT có điều tiết nhịp ($8\text{ Hz}$)**; đặt lên bàn cân so sánh **định tính và định lượng** ở hai cấp độ:
     - *Cấp độ kiến trúc AI:* **Behavior Tree (BT)** so với **Finite State Machine (FSM)** (và đối chiếu tổng quan với HFSM, Utility AI, GOAP).
     - *Cấp độ cơ chế thực thi bên trong BT:* **Tick-based / Polling BT** so với **Event-Driven BT (Observer Abort)**.
  2. **Trụ cột sản phẩm game thực nghiệm (Mục 3.1 & Mục 4.1, 4.2):** Xây dựng hoàn chỉnh tựa game đuổi bắt 3D bất đối xứng 4v4 (*ChaseGame* – 1 người chơi + 7 NPC) trên Unity 6 (URP) với kiến trúc tách biệt **Brain – Body** và cơ chế di chuyển lai (**Hybrid Movement**: `Mode.Direction` cho Player, `Mode.Agent` cho NPC AI).

---

## II. KHUNG SO SÁNH ĐỊNH TÍNH, ĐỊNH LƯỢNG & HÌNH ẢNH TRỰC QUAN TRONG BÁO CÁO

Để bài báo cáo thuyết phục hội đồng bảo vệ và trực quan như bài báo cáo mẫu, mọi phép so sánh trong **Phần 2 (Lý thuyết)** và **Phần 4 (Thực nghiệm)** đều được tổ chức theo cấu trúc 3 lớp: **(1) Tiêu chí Định tính $\rightarrow$ (2) Tiêu chí Định lượng $\rightarrow$ (3) Sơ đồ & Biểu đồ trực quan**.

---

### 1. Phép so sánh thứ nhất: Behavior Tree (BT) so với Finite State Machine (FSM)

#### 1.1. Bảng so sánh theo nhóm tiêu chí Định tính (Qualitative Criteria — Mục 2.1.3)

| Tiêu chí định tính | Finite State Machine (FSM) | Behavior Tree (Tick-based BT) | Nhận xét & Ưu thế |
| :--- | :--- | :--- | :--- |
| **1. Cấu trúc điều khiển & Luồng quyết định** | Đồ thị có hướng phẳng (*Directed Graph*); trạng thái hiện tại tự quyết định chuyển tiếp sang trạng thái nào tiếp theo. | Cây phân cấp có hướng ưu tiên (*Hierarchical Priority Tree*); luồng quyết định đi một chiều từ `Root` xuống `Leaf` qua `Selector` / `Sequence`. | **BT ưu thế:** Luồng ưu tiên thể hiện ngay trên cấu trúc cây từ trái sang phải, không bị rối dây chuyển tiếp. |
| **2. Tính đóng gói & Khả năng mở rộng (Modularity)** | **Liên kết chặt (Tight Coupling):** Thêm 1 trạng thái mới buộc phải sửa đổi bảng chuyển tiếp hoặc mã nguồn của nhiều trạng thái cũ để nối dây vào/ra. | **Liên kết lỏng (Decoupled):** Mỗi nhánh con (`Subtree` / `Sequence`) độc lập hoàn toàn; thêm hành vi mới chỉ cần chèn 1 nhánh vào `Selector` đúng vị trí ưu tiên. | **BT vượt trội:** Đảm bảo nguyên lý Đóng/Mở (*Open-Closed Principle*). |
| **3. Cơ chế lưu giữ trạng thái nhớ (State Memory)** | **Đóng gói cục bộ:** Biến trạng thái (như thời gian bắt đầu tìm kiếm, danh sách điểm quét) được lưu ngay trong các trường `private` của lớp trạng thái (`SearchState`, `HideState`). | **Tách biệt ra bộ nhớ ngoài:** Do cây duyệt lại từ `Root` mỗi tick và các node là phi trạng thái (*Stateless*), dữ liệu kéo dài qua nhiều tick phải đặt trên `Blackboard`. | **FSM gọn hơn về đóng gói dữ liệu cục bộ;** BT đánh đổi vài trường trên `Blackboard` để lấy tính phi trạng thái của Node. |
| **4. Khả năng tái sử dụng hành vi (Reusability)** | Thấp: Một trạng thái thường gắn cứng với các điều kiện chuyển tiếp đi ra các trạng thái cụ thể của phe đó. | Rất cao: Các `ConditionNode` và `ActionNode` chỉ nhận delegate `Func<Blackboard, ...>`, dễ dàng lắp ghép lại cho NPC thường hoặc phân thân `Decoy`. | **BT ưu thế:** Tách bạch hoàn toàn *Hành động* (`AIActions`) và *Cấu trúc chọn* (`BuildTree`). |
| **5. Khả năng giải thích & Gỡ lỗi (Explainability & Debugging)** | Dễ đọc khi số trạng thái nhỏ ($N \le 3$), nhưng rất khó lần vết khi xảy ra vòng lặp chuyển tiếp ngầm ở $N \ge 4$. | Mô hình hộp trắng (*White-box*): Tại mọi nhịp tick, luôn biết chính xác nhánh nào được chọn nhờ thứ tự ưu tiên cố định từ gốc xuống lá. | **BT ưu thế** khi hệ thống phình to. |

#### 1.2. Bảng so sánh theo nhóm tiêu chí Định lượng (Quantitative Metrics — Mục 2.1.3 & Mục 4.3)
Toàn bộ các chỉ số định lượng này đã được đo đạc trực tiếp từ mã nguồn và 240 trận mô phỏng của dự án:

| Nhóm chỉ số định lượng | Đơn vị đo | Công thức / Giá trị ở BT | Công thức / Giá trị ở FSM | Ý nghĩa thực nghiệm trong báo cáo |
| :--- | :---: | :---: | :---: | :--- |
| **1. Tốc độ tăng trưởng kích thước cấu trúc theo $N$ hành vi** | Số phần tử (Nodes / Transitions) | Tuyến tính: $$\text{Nodes}(N) = 3N - 1$$ *(Với $N=10$: **29 nodes**)* | Bậc hai: $$\text{Trans}(N) = N(N - 1)$$ *(Với $N=10$: **90 transitions**)* | Chứng minh bằng thực nghiệm `PriorityModel` luận điểm bùng nổ tổ hợp $\mathcal{O}(N^2)$ của FSM so với $\mathcal{O}(N)$ của BT. |
| **2. Chi phí cấu trúc khi thêm 1 hành vi mới (`Search` / `Hide`)** | $\Delta$ Phần tử & $\Delta\text{LOC}$ | - Chaser (`+Search`): **+1 node** (`8 → 9`), **+55 LOC**<br>- Runner (`+Hide`): **+4 nodes** (`5 → 9`), **+24 LOC** | - Chaser (`+Search`): **+5 transitions** (`6 → 11`), **+54 LOC**<br>- Runner (`+Hide`): **+4 transitions** (`2 → 6`), **+46 LOC** | Thêm 1 hành vi cho Chaser trên BT chỉ tốn đúng 1 nhánh `ActionNode`, trong khi FSM phải nối thêm 5 cạnh chuyển tiếp. |
| **3. Dung lượng mã nguồn tĩnh của lớp quyết định (`Static LOC`)** | Dòng code thực (`LOC`) | - `ChaserAIBrain`: **69 LOC**<br>- `RunnerAIBrain`: **46 LOC** | - `ChaserFsmBrain`: **81 LOC**<br>- `RunnerFsmBrain`: **74 LOC** | Ở cả 2 phe, lớp điều khiển BT đều ngắn gọn hơn lớp FSM tương đương từ **15% – 38%**. |
| **4. Chi phí CPU riêng phần chọn nhánh (`Selection Cost`)** | Nanoseconds / tick (`ns/tick`) | **$38,4\text{ ns}$** ($N=2$) $\rightarrow$ **$178,1\text{ ns}$** ($N=10$) | - FSM thuần: **$70,1\text{ ns} \rightarrow 349,1\text{ ns}$**<br>- FSM có thứ tự: **$67,8\text{ ns} \rightarrow 321,8\text{ ns}$** | BT duyệt nhanh gấp **~1,8 – 1,96 lần** FSM vì chỉ đi theo nhánh thắng, không phải quét bảng phẳng $N(N-1)$ dòng chuyển tiếp. |
| **5. Thời gian thực thi mỗi nhịp quyết định trong trận (`Decide Time`)** | Milliseconds / tick (`ms`) | - Chaser: **$0,0102\text{ ms}$**<br>- Runner: **$0,0238\text{ ms}$** *(trung bình chung)* | Tương đương ($< 0,03\text{ ms/tick}$, bao gồm cả Raycast và tìm điểm NavMesh dùng chung) | Chứng minh ở tần số $8\text{ Hz}$, cả 8 NPC chỉ tốn $\approx 0,2\text{ ms}$ mỗi giây — hoàn toàn nhẹ cho thiết bị di động. |
| **6. Hiệu quả lối chơi & Kết quả trận đấu (`Gameplay Outcome`)** | Tỉ lệ thắng (%) & Thời gian bắt hết (`s`) | - Chaser BT thắng: **$96,7\%$** ($21,64 \pm 3,88\text{s}$)<br>- Runner BT bị bắt: **$100\%$** ($21,74 \pm 4,11\text{s}$) | - Chaser FSM thắng: **$98,3\%$** ($23,51 \pm 4,66\text{s}$)<br>- Runner FSM bị bắt: **$95,0\%$** ($23,47 \pm 4,49\text{s}$) | Kiểm định Fisher ($p = 1,000$ và $p = 0,244 > 0,05$) khẳng định 2 kiến trúc tạo ra hành vi tương đương về chất lượng; ưu thế của BT nằm ở **khả năng mở rộng và bảo trì**. |

#### 1.3. Hệ thống Sơ đồ & Biểu đồ trực quan minh họa cho so sánh BT vs. FSM

##### (a) Sơ đồ trực quan so sánh cấu trúc mở rộng khi thêm hành vi `Search` cho Chaser (Đưa vào Mục 2.1.3 & 3.2.8)
Sơ đồ dưới đây giúp người đọc thấy ngay vì sao thêm 1 hành vi `Search` (màu cam) vào Chaser chỉ làm BT tăng **+1 node**, nhưng làm FSM tăng **+5 mũi tên chuyển tiếp**:

```mermaid
flowchart TB
    subgraph BT_CHASER["Kiến trúc Behavior Tree (ChaserAIBrain: 8 → 9 Nodes, chỉ thêm +1 nhánh)"]
        direction TB
        ROOT["Selector (Root)"]
        SEQ1["Sequence: Bắn"] --> C1["CanShoot?"] & A1["AimAndShoot"]
        SEQ2["Sequence: Đuổi"] --> C2["HasTarget?"] & A2["ChaseTarget"]
        SEARCH_BT["Action: SearchBranch<br/>(+1 Node mới chèn vào Selector)"]
        WANDER_BT["Action: Wander"]

        ROOT -->|"Ưu tiên 1"| SEQ1
        ROOT -->|"Ưu tiên 2"| SEQ2
        ROOT ==>|"Ưu tiên 3 (Mới)"| SEARCH_BT
        ROOT -->|"Ưu tiên 4"| WANDER_BT
    end

    subgraph FSM_CHASER["Kiến trúc Finite State Machine (ChaserFsmBrain: 6 → 11 Chuyển tiếp, phải nối +5 cạnh mới)"]
        direction LR
        S_SHOOT(("Shoot"))
        S_CHASE(("Chase"))
        S_SEARCH(("Search<br/>(Trạng thái mới)"))
        S_WANDER(("Wander"))

        S_SHOOT <-->|"2 cạnh cũ"| S_CHASE
        S_SHOOT <-->|"2 cạnh cũ"| S_WANDER
        S_CHASE <-->|"2 cạnh cũ"| S_WANDER

        S_SHOOT ==>|"Mất dấu (+1)"| S_SEARCH
        S_CHASE ==>|"Mất dấu (+2)"| S_SEARCH
        S_SEARCH ==>|"Đủ tầm bắn (+3)"| S_SHOOT
        S_SEARCH ==>|"Thấy lại mục tiêu (+4)"| S_CHASE
        S_SEARCH ==>|"Hết 6s tìm kiếm (+5)"| S_WANDER
    end

    style SEARCH_BT fill:#f9a825,stroke:#e65100,stroke-width:2px,color:#000
    style S_SEARCH fill:#f9a825,stroke:#e65100,stroke-width:2px,color:#000
```

##### (b) Bộ 6 Biểu đồ thực nghiệm định lượng (Đã có sẵn trong dự án để nhúng vào Mục 4.3)

````carousel
![Hình 4.5a: Tốc độ tăng trưởng kích thước cấu trúc — Số Node của BT tăng tuyến tính O(N) so với số Chuyển tiếp của FSM tăng bậc hai O(N²) khi số hành vi N tăng từ 2 đến 10](/Users/m1/.gemini/antigravity/brain/14cdd18d-f6b1-4b83-81e0-ad2925dedf3c/scaling.png)
<!-- slide -->
![Hình 4.5b: Chi phí thời gian chọn nhánh (Selection Cost ns/tick) — BT luôn nhanh hơn FSM thuần và FSM có thứ tự từ 1,8 đến gần 2 lần trên toàn dải N = 2..10](/Users/m1/.gemini/antigravity/brain/14cdd18d-f6b1-4b83-81e0-ad2925dedf3c/selection_cost.png)
<!-- slide -->
![Hình 4.1: Tỉ lệ thắng của phe Chaser kèm khoảng tin cậy Wilson 95% qua 4 cặp đấu (bt_bt, fsm_fsm, bt_fsm, fsm_bt) trên 120 trận mô phỏng](/Users/m1/.gemini/antigravity/brain/14cdd18d-f6b1-4b83-81e0-ad2925dedf3c/win_rate.png)
<!-- slide -->
![Hình 4.2: Biểu đồ hộp (Boxplot) phân bố thời gian bắt giữ Runner cuối cùng giữa 4 cặp đấu BT và FSM](/Users/m1/.gemini/antigravity/brain/14cdd18d-f6b1-4b83-81e0-ad2925dedf3c/capture_time_boxplot.png)
<!-- slide -->
![Hình 4.3: Thời gian thực thi trung bình mỗi nhịp quyết định (decide_ms) của Chaser và Runner — đều dưới 0,03 ms/tick](/Users/m1/.gemini/antigravity/brain/14cdd18d-f6b1-4b83-81e0-ad2925dedf3c/decide_ms.png)
<!-- slide -->
![Hình 4.4: Tần suất chuyển đổi hành vi mỗi phút (switches/min) minh chứng các hành vi mới (Search & Hide) hoạt động tích cực trong trận](/Users/m1/.gemini/antigravity/brain/14cdd18d-f6b1-4b83-81e0-ad2925dedf3c/behaviour_changes.png)
````

---

### 2. Phép so sánh thứ hai: Tick-based / Polling BT so với Event-Driven BT (Mục 2.2.2)

Đây là phần làm rõ lựa chọn kỹ thuật cốt lõi mà bạn đã chốt: **Vì sao trong các biến thể Execution Model của Behavior Tree, dự án chọn Tick-based / Polling BT (kết hợp Throttled Tick $8\text{ Hz}$ & Desynchronization) thay vì Event-Driven BT?**

#### 2.1. Sơ đồ trực quan đối chiếu cơ chế thực thi: Tick-based / Polling BT vs. Event-Driven BT

```mermaid
flowchart TB
    subgraph TICK_BT["1. Kỹ thuật Tick-based / Polling BT (Đang áp dụng trong dự án: Throttled 8 Hz)"]
        direction LR
        T_TIMER["Bộ đếm chu kỳ<br/>Δt = 1 / TickRateHz = 0,125s<br/>(+ Lệch pha ngẫu nhiên)"] -->|"Mỗi nhịp Tick"| T_SENSE["Sensor.Sense(bb)<br/>Quét vị trí & Raycast LOS"]
        T_SENSE -->|"Cập nhật Blackboard"| T_ROOT["Root.Tick(bb)<br/>Duyệt lại từ gốc xuống lá"]
        T_ROOT -->|"Short-circuit tại<br/>nhánh thỏa mãn đầu tiên"| T_ACT["Thực thi Action<br/>(MoveTo / UseAbility)"]
    end

    subgraph EVENT_BT["2. Kỹ thuật Event-Driven BT (Hướng sự kiện kèm Observer Abort)"]
        direction LR
        E_RUN["Giữ con trỏ cố định<br/>tại Node đang Running<br/>(Không duyệt lại từ Root)"]
        E_BB["Blackboard phát sự kiện<br/>OnValueChanged"] -->|"Kích hoạt"| E_OBS["Bộ giám sát<br/>Observer Abort"]
        E_OBS -->|"Ngắt cưỡng bức nhánh cũ<br/>& nhảy tới nhánh ưu tiên"| E_RUN
    end

    style T_ROOT fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style T_TIMER fill:#e1f5fe,stroke:#0277bd,stroke-width:2px,color:#000
    style E_OBS fill:#fff3e0,stroke:#ef6c00,stroke-width:2px,color:#000
```

#### 2.2. Bảng so sánh Định tính & Định lượng giữa Tick-based / Polling BT và Event-Driven BT (Bảng 2.4 trong Báo cáo)

| Tiêu chí so sánh | Phân loại | Tick-based / Polling BT mỗi Frame (60–120 Hz) | **Throttled Tick-based / Polling BT (8 Hz — Dự án chọn)** | Event-Driven BT (kèm Observer Abort) |
| :--- | :---: | :--- | :--- | :--- |
| **1. Nguyên lý duyệt cây** | Định tính | Mỗi frame đều gọi `Root.Tick(bb)` duyệt từ gốc xuống lá. | Chỉ gọi `Sensor.Sense(bb)` và `Root.Tick(bb)` mỗi $\Delta t = 0,125\text{s}$ ($8\text{ lần/giây}$), lệch pha giữa các NPC. | Giữ vị trí tại node đang `Running`; chỉ đánh giá lại khi `Blackboard` bắn sự kiện thay đổi dữ liệu. |
| **2. Mức độ phù hợp với dữ liệu không gian liên tục (Vị trí 3D, Khoảng cách, Góc nhìn Raycast)** | Định tính | Phù hợp tự nhiên vì tọa độ 3D của 8 nhân vật thay đổi liên tục mỗi frame. | **Rất phù hợp:** Lấy mẫu không gian 8 lần/giây khớp hoàn hảo với bài toán đuổi bắt 3D có tọa độ biến thiên liên tục. | **Kém hiệu quả cho dữ liệu liên tục:** Vì tọa độ $(x, y, z)$ đổi mỗi frame, bộ phát sự kiện khoảng cách vẫn phải chạy polling ngầm bên dưới để bắn sự kiện. |
| **3. Độ phức tạp kiến trúc & Cài đặt mã nguồn C#** | Định tính | Rất đơn giản, các Node hoàn toàn phi trạng thái (*Stateless*). | **Rất đơn giản & Minh bạch (Hộp trắng):** Lõi BT chỉ cần ~100 dòng code thuần C# (`Node`, `Selector`, `Sequence`, `ConditionNode`, `ActionNode`). | **Phức tạp cao:** Phải quản lý ngăn xếp node đang chạy (`Call Stack`), vòng đời `OnEnter`/`OnAbort`, đăng ký/hủy sự kiện trên `Blackboard`, dễ phát sinh lỗi rò rỉ sự kiện. |
| **4. Tần suất duyệt cây trên mỗi NPC** | Định lượng | $60 - 120\text{ ticks/giây}$ | **$8\text{ ticks/giây}$** (Giảm **$87\% - 93\%$** số lần duyệt so với Polling mỗi frame). | Phụ thuộc tần suất sự kiện ($0 - 20\text{ lần/giây}$). |
| **5. Thời gian trễ phản xạ tối đa (*Max Reaction Latency*)** | Định lượng | $8,3 - 16,6\text{ ms}$ (1 frame) | **$125\text{ ms}$ ($0,125\text{s}$)** — Nhanh hơn thời gian phản xạ thị giác tự nhiên của con người ($\approx 200 - 250\text{ ms}$). | Tức thì ngay khi sự kiện được phát (nhưng vẫn phụ thuộc chu kỳ cập nhật cảm biến). |
| **6. Chi phí CPU thực tế cho 1 lần duyệt cây (9 Nodes)** | Định lượng | $\approx 59 - 78\text{ ns}$ (chỉ duyệt cây) / $\approx 0,01 - 0,024\text{ ms}$ (gồm cả Action & NavMesh) | **$< 0,024\text{ ms/tick}$** $\Rightarrow$ Tổng ngân sách CPU cho cả 7–8 NPC chỉ tốn **$\approx 1,3 - 1,5\text{ ms}$ trên mỗi giây** ($< 0,15\%$ CPU). | Tiết kiệm được $\approx 50\text{ ns}$ duyệt node nhưng tốn thêm chi phí cấp phát bộ nhớ và gọi chuỗi callback `Observer`. |
| **7. Rủi ro tụt khung hình đồng loạt (*CPU Frame Spike*)** | Định lượng | Cao (cả 8 NPC cùng chạy Raycast và duyệt cây trong cùng 1 frame). | **Triệt tiêu hoàn toàn:** Khởi tạo `accum = Random.Range(0, tickInterval)` giúp rải đều 8 NPC sang các frame khác nhau. | Có thể xảy ra spike nếu một sự kiện toàn cục kích hoạt `Observer Abort` trên cả 8 NPC cùng lúc. |

> [!IMPORTANT]
> **Kết luận chốt trong Mục 2.2.6 của Báo cáo:**
> Với quy mô trận đấu **4v4 (7–8 NPC)** và cây hành vi có kích thước gọn (**9 nodes**, thời gian duyệt cây chỉ $\approx 60 - 80\text{ ns}$), việc áp dụng **Event-Driven BT** sẽ làm phức tạp hóa mã nguồn một cách không cần thiết mà không mang lại lợi ích hiệu năng đáng kể (do dữ liệu vị trí và tầm nhìn trong game đuổi bắt biến thiên liên tục). Ngược lại, kỹ thuật **Throttled Tick-based / Polling BT ($8\text{ Hz}$) kèm lệch pha ngẫu nhiên** giữ được trọn vẹn sự đơn giản, dễ kiểm thử, phản xạ nhanh ($125\text{ ms}$) và chỉ tiêu tốn dưới $0,024\text{ ms/tick}$.

---

## III. CÂY MỤC LỤC TỔNG QUAN & CHI TIẾT TOÀN BỘ BÁO CÁO

Cây mục lục hoàn chỉnh của quyển báo cáo tổng (đã tích hợp đầy đủ các mục so sánh định tính, định lượng và hình ảnh ở trên):

- **TRANG BÌA & TRANG PHỤ BÌA**
- **LỜI CẢM ƠN**
- **MỤC LỤC**
- **DANH MỤC HÌNH VẼ** *(24 hình: gồm sơ đồ lý thuyết, sơ đồ đối chiếu BT vs FSM, sơ đồ Tick-based vs Event-Driven, ảnh chụp màn hình game, lưu đồ thuật toán và 6 biểu đồ thực nghiệm PNG)*
- **DANH MỤC BẢNG BIỂU** *(31 bảng: gồm bảng so sánh định tính, bảng chỉ số định lượng, bảng GDD, bảng tham số cấu hình và bảng thống kê thực nghiệm)*
- **DANH MỤC THUẬT NGỮ VIẾT TẮT**
- **LỜI MỞ ĐẦU** *(1. Lý do chọn đề tài; 2. Mục đích nghiên cứu; 3. Đối tượng và phạm vi nghiên cứu; 4. Phương pháp nghiên cứu; 5. Ý nghĩa khoa học và thực tiễn; 6. Bố cục báo cáo)*
- **PHẦN 1: TỔNG QUAN LÝ THUYẾT**
  - `1.1.` Thể loại game đuổi bắt bất đối xứng và bài toán điều khiển NPC *(1.1.1. Đặc trưng thể loại; 1.1.2. Vai trò của NPC đồng đội và đối thủ; 1.1.3. Yêu cầu đối với hệ thống AI 3D thời gian thực)*
  - `1.2.` Lý thuyết về điều khiển chuyển động và nhận thức môi trường của tác tử *(1.2.1. Chu trình Sense–Think–Act; 1.2.2. Hành vi lái Steering & RVO; 1.2.3. Lưới điều hướng NavMesh; 1.2.4. Nhận thức thị giác Raycast LOS & hiện tượng State/Target Thrashing; 1.2.5. Định nghĩa hành vi NPC tự nhiên và hiệu quả)*
  - `1.3.` Các khái niệm nền tảng về kiến trúc ra quyết định *(1.3.1. FSM; 1.3.2. Behavior Tree; 1.3.3. Blackboard & Brain–Body Separation; 1.3.4. Hybrid Movement; 1.3.5. Mối quan hệ giữa các khái niệm)*
  - `1.4.` Công cụ và nền tảng sử dụng *(1.4.1. Unity 6 URP & NavMesh; 1.4.2. Ngôn ngữ C#, VContainer DI & các mẫu thiết kế; 1.4.3. Git, Assembly Definition & công cụ benchmark Python)*
  - `1.5.` Tiểu kết chương
- **PHẦN 2: NGHIÊN CỨU VỀ KIẾN TRÚC BEHAVIOR TREE VÀ HỆ THỐNG ĐIỀU KHIỂN HÀNH VI NPC**
  - `2.1.` Nghiên cứu và so sánh các kiến trúc ra quyết định cho NPC *(2.1.1. Bài toán ra quyết định theo độ ưu tiên; 2.1.2. Khảo sát FSM, HFSM, BT, Utility AI, GOAP; **2.1.3. So sánh định tính và định lượng chuyên sâu giữa Behavior Tree và FSM kèm sơ đồ cấu trúc**)*
  - `2.2.` Phân loại các biến thể kỹ thuật của Behavior Tree và lựa chọn cơ chế thực thi *(2.2.1. Bốn tiêu chí phân loại BT; **2.2.2. Phân tích và so sánh định tính – định lượng giữa Tick-based / Polling BT với Event-Driven BT kèm sơ đồ luồng thực thi**; 2.2.3. Phân loại theo logic quyết định; 2.2.4. Phân loại theo kiến trúc bộ nhớ trong Unity C#; 2.2.5. Phân loại theo cấu trúc đồ thị & lai ghép; 2.2.6. Chốt phương án kỹ thuật BT cho dự án)*
  - `2.3.` Nghiên cứu các thuật toán nhận thức, chọn hướng và chống dao động trạng thái *(2.3.1. Kiểm tra đường nhìn thẳng xuyên đồng đội; 2.3.2. Thuật toán khóa mục tiêu có độ bám dính Target Stickiness; 2.3.3. Cơ chế trễ hai ngưỡng Flee Hysteresis; 2.3.4. Thuật toán hình học chọn điểm chạy trốn đa góc, điểm ẩn nấp Cover, điểm lùng sục Search và đi tuần Wander; 2.3.5. Phương pháp kiểm định và đo đạc thực nghiệm AI)*
  - `2.4.` Tiểu kết chương *(Bảng tổng hợp các phương pháp được lựa chọn)*
- **PHẦN 3: THIẾT KẾ VÀ XÂY DỰNG HỆ THỐNG GAME & AI NPC**
  - `3.1.` Thiết kế trò chơi (GDD) và xây dựng các phân hệ nền tảng *(3.1.1. Tổng quan GDD ChaseGame; 3.1.2. Kiến trúc Brain–Body & VContainer DI; 3.1.3. Thực thể Character & Command Gating; 3.1.4. Cơ chế Hybrid Movement Mode Direction / Mode Agent; 3.1.5. PlayerBrain & Camera Orbit 3D chống xuyên tường; 3.1.6. Hệ thống kỹ năng Gun/EggProjectile, SpeedBoost, Decoy/DecoyLure; 3.1.7. Hệ thống bắt giam JailService & Lồng giam vật lý Cage; 3.1.8. Vòng đời trận đấu RoleReveal, HeadStart 10s, Playing 90s, Ended; 3.1.9. SpawnManager, TeamRoster & Animation BlendTree; 3.1.10. Giao diện HUD, Aim Assist & Menu)*
  - `3.2.` Xây dựng hệ thống AI NPC dựa trên Tick-based Behavior Tree và khung đối chứng FSM *(3.2.1. Kiến trúc AIBrain & Throttled Tick 8 Hz lệch pha; 3.2.2. Cài đặt lõi Tick-based BT Engine thuần C#; 3.2.3. Thiết kế Blackboard & AIConfig; 3.2.4. Cài đặt Sensor, LOS Raycast & công thức Stickiness; 3.2.5. Thư viện hành động dùng chung AIActions/ChaserActions/RunnerActions; 3.2.6. Thiết kế cây hành vi ChaserAIBrain 4 nhánh; 3.2.7. Thiết kế cây hành vi RunnerAIBrain & chế độ phân thân; 3.2.8. Cài đặt bộ não đối chứng ChaserFsmBrain & RunnerFsmBrain; 3.2.9. Công cụ đo DecisionStats & PriorityModel)*
  - `3.3.` Tiểu kết chương
- **PHẦN 4: ĐÁNH GIÁ KẾT QUẢ**
  - `4.1.` Kết quả xây dựng sản phẩm
  - `4.2.` Kiểm thử tính đúng đắn *(4.2.1. Kiểm thử đơn vị EditMode; 4.2.2. Kiểm thử kịch bản tình huống PlayMode C1–C5 và R1–R5 trên cả BT và FSM)*
  - `4.3.` Thực nghiệm đánh giá và so sánh định lượng Behavior Tree (Tick-based BT) với FSM *(4.3.1. Kiểm định tốc độ mô phỏng 1x vs 3x; 4.3.2. Kết quả 240 trận mô phỏng 8 AI qua 4 cặp đấu kèm biểu đồ Win Rate, Capture Time Boxplot, Decide Time và Behaviour Switches; 4.3.3. Đánh giá định lượng chi phí mở rộng hành vi Search & Hide; 4.3.4. Đánh giá tốc độ tăng trưởng cấu trúc và chi phí chọn nhánh từ $N=2\dots 10$ kèm biểu đồ Scaling & Selection Cost; 4.3.5. Nhận xét tổng hợp)*
  - `4.4.` Đánh giá theo mục tiêu nghiên cứu
  - `4.5.` Hạn chế và hướng phát triển
  - `4.6.` Tiểu kết chương
- **KẾT LUẬN & TÀI LIỆU THAM KHẢO**

---

## IV. BƯỚC TIẾP THEO

Đề cương và hệ thống bảng/biểu đồ so sánh Định tính – Định lượng trên đã khớp hoàn toàn với chuẩn của bài báo cáo mẫu và tận dụng tối đa bộ dữ liệu thực nghiệm của dự án.

Bạn muốn mình:
1. **Xuất ngay bản Đề cương & Khung so sánh chi tiết này** vào thư mục `docs/` của dự án (ví dụ: `docs/de_cuong_bao_cao_tot_nghiep.md`), hay
2. **Bắt đầu viết toàn văn nội dung báo cáo tổng** theo từng phần (bắt đầu từ Khối mở đầu + Phần 1 + Phần 2)?