ECOLIFE Chaingmai University

Assets/
├── Scenes/
│   ├── MainMenu.unity
│   ├── CityMap.unity       ← แผนที่ isometric หลัก
│   └── DayRoutine.unity    ← เลือกกิจกรรมรายวัน
├── Scripts/
│   ├── Core/
│   │   ├── DayManager.cs       ← ควบคุมเวลา เช้า/บ่าย/เย็น
│   │   ├── PlayerStats.cs      ← carbon, health, money, happiness
│   │   └── SimulationEngine.cs ← คำนวณผลกระทบสะสม
│   ├── Activities/
│   │   ├── ActivityData.cs     ← ScriptableObject
│   │   └── ActivityManager.cs  ← logic เลือก apply effect
│   ├── AI/
│   │   └── CoachManager.cs     ← rule-based + optional API call
│   └── UI/
│       ├── StatBarUI.cs
│       ├── TimeSlotUI.cs
│       └── DashboardUI.cs
├── ScriptableObjects/
│   └── Activities/             ← ข้อมูลแต่ละกิจกรรม (json-like)
└── Art/
    ├── Tilemap/                ← isometric tiles
    └── Characters/             ← sprite sheets


✅ Phase 1 — Setup & โครงสร้าง (เสร็จแล้ว)
✅
Unity 6.3 LTS ติดตั้งแล้ว
Done
✅
Folder structure ครบ
Scripts, Art, ScriptableObjects, Scenes
Done
✅
TextMeshPro ติดตั้ง
Done
✅
Input System ติดตั้ง
Done
✅
Script files สร้างครบ 9 ไฟล์
PlayerStats, DayManager, SimulationEngine, ActivityData, ActivityManager, CoachManager, StatBarUI, TimeSlotUI, DashboardUI
Done
🔥 Phase 2 — เขียน Script Core (ทำตอนนี้)
⚡
PlayerStats.cs — ใส่ logic จริง
carbon, health, money, happiness + ApplyActivity()
ทำก่อน
⚡
DayManager.cs — loop วันหลัก
Morning → Afternoon → Evening → Night → NextDay
ทำก่อน
⚡
SimulationEngine.cs — คำนวณผล
carbon สะสม, health decay ระยะยาว
ทำก่อน
⚡
ActivityData.cs — ScriptableObject
ใส่ field ให้ครบ + สร้าง Asset ตัวอย่าง 6 กิจกรรม
ทำก่อน
🎨 Phase 3 — สร้าง UI & Prefab
🃏
ActivityCardUI.cs — ยังไม่มีในโปรเจกต์!
ต้องสร้างใหม่ + Prefab การ์ดกิจกรรม
ขาดอยู่
📋
ActivityPanelManager.cs — ยังไม่มีในโปรเจกต์!
ตัว spawn card และรับ callback เลือกกิจกรรม
ขาดอยู่
🖥️
ตั้ง Canvas + HUD
StatBar, TimeSlot, Day counter บน screen
ถัดไป
📊
StatBarUI.cs — เชื่อมกับ PlayerStats
update bar ตาม carbon/health/money
ถัดไป
🗺️ Phase 4 — Setup Scenes
🎬
DayRoutine.unity — Scene หลัก
ใส่ DayManager, Canvas, ActivityPanel
ถัดไป
🏠
MainMenu.unity
ปุ่มเริ่มเกม, โหลดเกม
ถัดไป
🗺️
CityMap.unity — Isometric map
Tilemap, clickable buildings
ทีหลัง
🤖 Phase 5 — AI Coach + Dashboard
🤖
CoachManager.cs — rule-based logic
ดู stats → ออก tip ทุกสิ้นวัน
Phase 5
📈
DashboardUI.cs — graph carbon/health
วาด line chart ด้วย Unity LineRenderer
Phase 5
🏆
Challenge System
No plastic 3 วัน, เดิน 5,000 ก้าว


🌿 EcoLife Unity Project Workflow & Architecture
🎯 Core Project Goal
สร้างเกม Simulation 2.5D Isometric ที่ผู้เล่นต้องบริหารจัดการทรัพยากร (Carbon, Health, Money) ผ่านกิจกรรมรายวัน เพื่อสะท้อนผลกระทบด้านสิ่งแวดล้อม โดยใช้ C# 100% (Type-safe) และ Unity 6 (URP)

🛠 1. Technical Architecture (The Source of Truth)
AI ต้องยึดถือโครงสร้างนี้เป็นหลักเพื่อป้องกัน Namespace/Variable Error:

Singleton Pattern: ใช้ Instance สำหรับ PlayerStats และ DayManager

Observer Pattern: ใช้ Action (Events) ในการสื่อสารระหว่าง Logic และ UI (ห้ามใช้ Update ดึงข้อมูลตลอดเวลา)

Data-Driven: ใช้ ScriptableObject (ActivityData) ในการนิยามกิจกรรม

🚀 2. Development Roadmap (Priority Order)
Priority 1: Core Logic (The Backend) 🟢
สถานะ: กำลังดำเนินการ (Phase 2)

PlayerStats.cs: จัดการ Carbon, Health, Money, Happiness (0-100 Clamped).

DayManager.cs: ควบคุม Loop เวลา (Morning -> Night) และการเลื่อนวัน.

SimulationEngine.cs: คำนวณ Passive Effect เช่น Pollution Penalty ตอนสิ้นวัน.

ActivityData.cs: โครงสร้างข้อมูลสำหรับสร้างกิจกรรม (SO).

Priority 2: UI Foundation (Visual Feedback) 🟡
สถานะ: Phase 3

StatBarUI.cs: เชื่อมต่อกับ PlayerStats.OnStatsChanged เพื่ออัปเดต Gauge/Text.

ActivityCardUI.cs: สคริปต์สำหรับการแสดงผลการ์ดกิจกรรมแต่ละใบ.

ActivityPanelManager.cs: จัดการการ Spawn และการเลือกการ์ดใน Scene DayRoutine.

Priority 3: Isometric Interaction (The Map) 🔵
สถานะ: Phase 4

Isometric Tilemap: Setup Grid 1:0.5 สำหรับ 2.5D Visuals.

BuildingActivity.cs: ตัวเชื่อม (Bridge) ระหว่างการคลิกตึกบนแผนที่ กับการเรียกใช้ ActivityManager.

Priority 4: Intelligence & Polishing 🟣
สถานะ: Phase 5

CoachManager.cs: ระบบ AI Coach ให้คำแนะนำตามเงื่อนไข (Rule-based).

DashboardUI.cs: ระบบกราฟแสดงแนวโน้ม Carbon/Health.

⚠️ Essential Rules for AI Assistant
Variable Names: ห้ามเปลี่ยนชื่อ carbon เป็น carbonScore หรือชื่ออื่นที่นอกเหนือจากสถาปัตยกรรมปัจจุบัน

Communication: ทุกครั้งที่ค่า Stats เปลี่ยน ต้องเรียกผ่าน ApplyActivity() เพื่อให้ Trigger OnStatsChanged

Time System: การทำกิจกรรม 1 อย่าง = DayManager.Instance.NextPeriod() 1 ครั้งเสมอ

UI Tooling: ใช้ TextMeshPro (TMP) สำหรับข้อความทั้งหมด ห้ามใช้ Legacy UI Text

📂 Folder Structure Reference
Plaintext
Assets/_Project/
├── Scripts/
│   ├── Core/ (Stats, Time, Sim)
│   ├── Activities/ (SO logic, Management)
│   ├── UI/ (Displays, HUD)
│   └── AI/ (Coach logic)
├── ScriptableObjects/ (Data assets)
├── Scenes/ (CityMap, DayRoutine, MainMenu)
└── Art/ (Tilesets, Sprites)