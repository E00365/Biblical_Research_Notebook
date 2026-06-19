# Backlog und Commit-Plan

## Ziel

Dieser Plan beschreibt einen realistischen Weg bis zur ersten produktiven Nutzung und weiter bis zum Screenshot-Stand.

## Meilenstein A – Projektfundament

### Commits 1–15

```text
01 chore: create solution and repository structure
02 docs: add product vision and README
03 feat(domain): add base entity and value object conventions
04 feat(domain): add spiritual goal model
05 feat(domain): add biblical principle model
06 feat(domain): add topic model
07 feat(domain): add scripture reference model
08 feat(domain): add source reference model
09 test(domain): add basic entity tests
10 feat(storage): add SQLite database initialization
11 feat(storage): add migration infrastructure
12 feat(storage): add spiritual goal repository
13 feat(storage): add biblical principle repository
14 feat(app): add main window shell
15 docs: add development run notes
```

Ergebnis: Anwendung startet, Grundstruktur steht, Datenbank wird angelegt.

## Meilenstein B – Geistige Entwicklung erfassen

### Commits 16–40

```text
16 feat(app): add navigation shell
17 feat(ui): add spiritual goals list
18 feat(ui): add spiritual goal editor
19 feat(app): connect goal editor to repository
20 feat(domain): add goal status and priority rules
21 test(domain): add spiritual goal status tests
22 feat(ui): add biblical principles list
23 feat(ui): add biblical principle editor
24 feat(app): connect principles to storage
25 feat(domain): add personal application model
26 feat(domain): add reflection note model
27 feat(ui): add application and reflection fields
28 feat(storage): persist applications and reflections
29 feat(app): link goals to principles
30 feat(ui): show linked principles on goal detail
31 feat(ui): add next steps list
32 feat(storage): persist next steps
33 test(app): add goal-principle linking tests
34 fix(ui): improve validation for required titles
35 feat(app): add simple dashboard placeholder
36 docs: add quick start for first spiritual goal
37 test(storage): add repository roundtrip tests
38 fix(storage): harden database initialization
39 docs: document spiritual development workflow
40 release: prepare first internal preview
```

Ergebnis: Erste private Nutzung möglich, aber noch ohne starke Themen-/Quellenarbeit.

## Meilenstein C – Bibelstellen, Themen, Quellen

### Commits 41–70

```text
41 feat(ui): add topic list
42 feat(ui): add topic editor
43 feat(app): link principles to topics
44 feat(ui): add topic tree view
45 feat(domain): add topic relation model
46 feat(ui): add related topics section
47 feat(ui): add scripture reference editor
48 feat(app): link scriptures to principles
49 feat(app): link scriptures to topics
50 feat(domain): add scripture role enum
51 feat(ui): add scripture role selector
52 feat(storage): persist scripture links
53 test(app): add scripture linking tests
54 feat(ui): add source list
55 feat(ui): add source editor
56 feat(domain): add source type enum
57 feat(app): add WOL/web link source handling
58 feat(app): link sources to principles
59 feat(app): link sources to topics
60 feat(ui): add source context panel
61 feat(ui): add markdown note editor
62 feat(app): link notes to goals and principles
63 feat(app): link notes to topics and sources
64 feat(search): add simple text search
65 feat(search): show search result categories
66 feat(backup): add manual backup creation
67 feat(backup): write backup manifest
68 test(backup): add backup manifest tests
69 docs: add content entry workflow
70 release: prepare productive preview
```

Ergebnis: App ist erstmals sinnvoll produktiv nutzbar.

## Meilenstein D – Dashboard und Stabilität

### Commits 71–95

```text
71 feat(dashboard): show active spiritual goals
72 feat(dashboard): show next steps
73 feat(dashboard): show open reflections
74 feat(dashboard): show active study questions
75 feat(dashboard): show recently updated items
76 feat(ui): add status badges
77 feat/ui: add priority badges
78 feat(search): add filters for status and type
79 feat(search): add topic filter
80 feat(backup): add backup location setting
81 feat(backup): add restore validation
82 feat(export): add basic markdown export
83 feat(export): export spiritual goals as markdown
84 feat(export): export principles as markdown
85 feat(export): export topics and scriptures as markdown
86 test(export): add markdown export tests
87 fix(ui): improve empty state messages
88 fix(ui): improve error handling for save operations
89 docs: add user guide draft
90 docs: add backup and export notes
91 test(app): add dashboard service tests
92 refactor(app): simplify linking services
93 fix(storage): improve transaction handling
94 release: prepare V0.4 usable build
95 docs: add V0.4 release notes
```

Ergebnis: V0.4 ist alltagstauglich.

## Meilenstein E – V1.0 Produktiver Kern

### Commits 96–125

```text
96 feat(study): add study project model
97 feat(study): add study project editor
98 feat(study): add study questions
99 feat(study): link projects to topics
100 feat(study): link projects to scriptures
101 feat(study): link projects to sources
102 feat(curriculum): add curriculum model
103 feat(curriculum): add curriculum parts
104 feat(curriculum): add curriculum lessons
105 feat(curriculum): add lesson editor
106 feat(curriculum): link lessons to topics
107 feat(curriculum): link lessons to scriptures
108 feat(curriculum): link lessons to sources
109 feat(curriculum): add lesson progress status
110 feat(export): add Obsidian folder export draft
111 feat(export): add wiki-link generation option
112 feat(glossary): add simple glossary term model
113 feat(glossary): add glossary editor
114 feat(glossary): link terms to topics and scriptures
115 feat(ui): add glossary navigation
116 test(curriculum): add lesson linking tests
117 test(study): add study project tests
118 test(glossary): add glossary tests
119 docs: add V1 user manual draft
120 docs: add V1 acceptance checklist
121 fix(ui): polish validation and save states
122 fix(export): improve markdown filenames
123 refactor(storage): prepare migration for V1 schema
124 release: prepare V1.0 candidate
125 docs: add V1.0 release notes
```

Ergebnis: V1.0 als produktiver Kern.

## Meilenstein F – Screenshot-nahe UI

### Commits 126–160

```text
126 feat(ui): add grouped left navigation
127 feat(ui): add ribbon or command bar
128 feat(ui): add global search field
129 feat(ui): add dashboard cards layout
130 feat(ui): add detail tabs for principles
131 feat(ui): add right scripture panel
132 feat(ui): add right source panel
133 feat(ui): add timeline excerpt panel
134 feat(ui): add status bar
135 feat(ui): add backup status indicator
136 feat(ui): add icons and visual hierarchy
137 feat(ui): add consistent spacing and typography
138 feat(ui): add theme colors
139 feat(ui): save and restore window layout
140 feat(ui): add keyboard shortcuts
141 feat(ui): add context menus
142 feat(ui): add quick add commands
143 feat(ui): improve empty dashboard state
144 feat(ui): add sample data command for development
145 test(ui): add viewmodel tests for dashboard
146 test(ui): add viewmodel tests for detail panels
147 fix(ui): improve resizing behavior
148 fix(ui): improve high DPI behavior
149 docs: add screenshot explanation
150 docs: update UI concept
151 refactor(ui): split dashboard components
152 refactor(ui): split detail panel components
153 fix(ui): improve navigation state
154 fix(ui): improve search result navigation
155 fix(ui): improve source link opening
156 docs: add UI usability notes
157 release: prepare V1.1 UI preview
158 fix: final UI polish
159 docs: add V1.1 release notes
160 release: tag screenshot-level preview
```

Ergebnis: Stand ähnlich Konzept-Screenshot.

## Realistische Einschätzung

- Erste echte Nutzung: ca. 45–70 Commits.
- Gute alltagstaugliche V0.4: ca. 70–95 Commits.
- Runde V1.0: ca. 95–125 Commits.
- Screenshot-nahe Oberfläche: ca. 130–160 Commits.

Diese Zahlen setzen kleine, nachvollziehbare Commits voraus. Weniger Commits sind möglich, wären aber weniger wartbar.
