# DeICEer — Game Design Document

**Working title:** DeICEer  
**Genre:** Single-player casual first-person 3D crafting / press-your-luck survival  
**Tone:** Satirical dystopian allegory (fictionalized alternate America)  
**Session length:** One “day” ≈ 10–20 minutes  
**Target team:** Small / AI-assisted indie  
**Version:** 0.3.1

---

## 1. Pitch

**Mateo Reyes** is a **legal citizen** of the **Federated States of Ameridia**. That did not stop the **Civic Extraction Authority (CEA)** under **President Orson Vale** from taking his family into detention and moving them toward deportation. Mateo cannot “paper” his way out of his own grief—he already has status. What he can do is run a clandestine Undercurrent workshop that forges documents, tools, and sabotage gear **for other people**: neighbors, community members, and other detained families who will not survive the machine without help.

Each day at the bench he heats, stamps, and assembles—raising an item’s **Street Value** and usefulness with every successful strike. Push too far and the piece **botches**: worthless, noisy, and dangerous to whoever receives it. Shipping bad work (or getting the shop noticed) raises **Heat**: the CEA’s suspicion of his workshop and network. He is not hiding from a status check on himself; he is risking retaliation, surveillance, arrest, and the loss of his own freedom because he is aiding others.

Finished work feeds a **Contraption Rack** (passive, stackable buffs) and a **Drop Counter** that must meet escalating daily demands—protection tickets for people in danger, raid-pressure prep, and the ticking **Family Transfer Timer**. Survive enough days, starve Vale’s machine, free his family, and force a finale at **Vale Spire**.

---

## 2. Design Pillars

| Pillar | Meaning in play |
| --- | --- |
| **Hands in the forge** | First-person tactile crafting is the core toy—not menus, not card drafts. |
| **Press your luck** | Each stamp/strike can raise value; overwork risks a detectable botch. |
| **Protect others** | Forged goods are for neighbors and other families—not Mateo's own papers. |
| **Without getting caught** | Heat = CEA suspicion of the shop/network. Max Heat = compromised workshop / Mateo detained = day fail. |
| **Meet the demands** | Escalating protection quotas gate survival to the next day. |
| **Family clock** | Transfer Timer is the personal campaign stake; slow days deepen the trail. |
| **Short casual days** | Tight loop: craft → rack/contraptions → fulfill → resolve night risk → sleep. |

---

## 3. Fiction (locked)

| Allegory | In-fiction |
| --- | --- |
| Agency | **Civic Extraction Authority (CEA)** / **Extractors** |
| Ruler | **President Orson Vale** |
| Nation / capital | **Federated States of Ameridia** / **Goldharbor**, **Vale Spire** |
| Detention | **Holding Hives**, **Processing Gardens**, **Transit Pens** |
| Resistance | **The Undercurrent** (fixer: **Nia Okonkwo**) |
| Media | **Amberline News** |

Invented names only; satire with teeth; no real agency marks or living-person likenesses.

### Protagonist
- **Mateo Reyes** — Ameridian **citizen**; former municipal logistics clerk (knows forms, routes, warehouses).  
- **Motivation:** Rescue his detained family **and** keep forging for others so the community is not erased while he fights.  
- **Risk:** Citizenship does not make the workshop legal. Aiding targets of the CEA exposes him to raids, blacklisting, prosecution, and detention as a collaborator—not as an undocumented person seeking papers for himself.  
- **UI / copy rule:** Never frame Mateo as needing a pass, failing an ID check on himself, or “staying undocumented.” Suspicion copy targets **the bench, the chute, the network**.

---

## 4. Mechanic Remap (reference → ours)

| Reference fantasy (ForgeTax-like) | DeICEer theming |
| --- | --- |
| Heat blade + hammer on anvil | **Workbench stations:** heat lamp / chemical bath / type-die / rivet press / circuit iron |
| Strikes raise monetary value | Strikes raise **Street Value** + **Op Quality** (how well the piece serves a protection demand tag) |
| Too many strikes → shatter → $0 | Too many ops → **Botch**: item ruined; if shipped to others, risks exposing them **and** spiking shop **Heat** |
| Feed items into relic machine | Feed finished pieces into the **Contraption Rack** for stackable passives |
| Tribute quota to a boss | **Daily Demands** = people to protect + raid-pressure prep + family-aid quotas |
| Survive to next day | Clear demands + keep Heat below fail → **Next Day**; else shop raided / Mateo detained / family depth +1 |

Original presentation, UI copy, item names, and VFX—do not clone reference IP.

---

## 5. Core Day Loop (Casual)

```
Morning briefing (who needs help today + Timer + Heat)
  → Craft at first-person stations (press-your-luck)
  → Optionally feed items into Contraption Rack
  → Place required goods on the Drop Counter / chute (for others)
  → Night resolve (delivery risk for recipients / network)
  → Day summary → Next Day or Fail
```

**No open world. No deckbuilder.** The workshop *is* the game space.

---

## 6. Crafting & Press-Your-Luck

### Stations (slice → expand)
1. **Blank prep** — choose recipe meant for **recipients** (community day pass, work badge, jammer, bolt cutters, decoy crate…).  
2. **Work** — repeatable first-person action (stamp / strike / solder / press). Each success:  
   - +Value / +Quality  
   - +**Stress** on the piece  
3. **Finish** — accept the piece as-is, or risk another hit.

### Botch rules
- Stress exceeds a hidden (or partially telegraphed) threshold → **Botch**.  
- Botched items cannot fulfill protection demands; scrapping them in-shop is safe.  
- Shipping a near-botch or “hot” piece may still help someone short-term but adds **Heat** (shop/network exposure) and can endanger the recipient.  
- Contraptions can shift thresholds, show Stress pips, or add “safe” free hits.

### Skill expression
- Audio/visual tells before shatter (metal cry, ink bleed, spark stutter).  
- Optional assist slider for casual players (wider safe window).  
- Recipes unlock via meta, not a huge RPG tree.

---

## 7. Contraption Rack (Relic Synergies)

- Insert finished items (or rare components) into rack slots.  
- Unlocks / upgrades **passive, stackable buffs**, e.g.:  
  - Cooler die (Stress builds slower)  
  - Quiet ink (shipped aid generates less shop Heat)  
  - Second chute (fulfill two demand tags at once)  
  - Timer grease (small Transfer Timer refund on perfect crafts)  
- Synergy examples: *Quiet ink* + *Community Day Pass* recipe → high-risk checkpoint aid tickets become safer for recipients and for the shop.  
- Rack persists across days within a campaign; a Heat crisis may force sacrificing a contraption to avoid Mateo’s arrest.

---

## 8. Escalating Daily Demands

Each morning, 1–3 **protection tickets** land on the corkboard / Drop Counter—named or typed requests for people Mateo is trying to shield (plus personal family pressure):

| Source | Example demand | Failure cost |
| --- | --- | --- |
| **Neighbors / community** | “2× Community Day Passes for the Ruiz kids’ aunt, Quality ≥ 2” | Person(s) detained or displaced; lose Undercurrent Favor |
| **Raid pressure** | “Jammer before curfew sweep” / scrap levy to keep lookouts paid | **Heat +1** or forced scrap tax (shop exposure) |
| **Family aid** | “Transfer decoy crate” / trail bait for Elena / Sofía / Luis | Transfer Timer worsens faster |

Quotas escalate by day count and campaign phase (more tags, higher Quality, multi-item sets). Meeting them is how the network survives the day—and how Mateo funds the Spire push—not how he “buys” his own citizenship.

---

## 9. Heat & Family Transfer Timer

**Heat (0–max):** The CEA’s running suspicion of **Mateo’s workshop and Undercurrent links**. Raised by botched or noisy shipments, failed night drops, ignored raid-pressure tickets, and loud recipes. At max → Extractors hit the shop → Mateo is detained or the bench is burned → **day/run fail** (meta scraps only). Heat is **not** an immigration-status meter for Mateo.

**Transfer Timer:** Personal campaign countdown for **his** detained family. Slow/failed family-aid days increase **Family Depth** (harder late demands, worse finale modifiers). Strong family-aid crafts and certain contraptions buy time—while community tickets keep the broader fight alive.

Both meters stay visible in-workshop (lamp / radio / corkboard). Copy: “Shop Heat” / “Network Exposure,” never “Your papers.”

---

## 10. Where Stealth & Sabotage Fit

**Decision: Workshop-primary + light Night Resolve (not stealth action game).**

| Layer | Role |
| --- | --- |
| **Workshop (90%)** | Crafting, rack, protection quotas—the addictive loop |
| **Night Resolve (10%)** | After the chute closes, a short first-person or cinematic **drop**: move finished aid to a dead-drop hatch / courier window in the same basement block. Risk checks reflect **exposing the network or recipients**, modified by item Quality, shop Heat, and contraptions—not Mateo bluffing a personal ID inspection. |
| **Sabotage fantasy** | Recipes and demand tags (jammers, fake warrants **for others**, Amberline scrubbers) that ease later days / finale—not free-roam facility raids |

**Rejected for v1:** free-roam stealth maps, deckbuilder ops, tactics grid. If Night Resolve tests well, later add 2–3 authored “delivery closets,” still ≤60 seconds.

---

## 11. Campaign Meta-Arc

Persistent **campaign** of days (roguelite-lite: fail a day = setback, not full wipe of all unlocks).

| Phase | Focus |
| --- | --- |
| **I** | Learn stations; first community tickets; meet Nia; Heat = shop exposure tutorial |
| **II** | Unlock sabotage/aid recipes; Contraption Rack depth; manage Timer |
| **III** | Escalating multi-person quotas; CEA crackdowns on the network |
| **IV — Spire** | Special demand chain crafting the Spire package (credentials and tools **used by the operation**, broadcast payload, breach tools); finale day under extreme quota + Vale modifiers |

**Endings (simple):** Quiet Dawn (low Heat Spire package + family saved + network intact), Scarred Win (high Heat / Mateo nearly burned but quota met), Empty House (Vale package shipped, family depth maxed).

---

## 12. UI / Feel

- First-person arms, readable station prompts, Stress telegraph.  
- Always-on: **Shop Heat** lamp, Family Timer clock, today’s **protection tickets** (who the goods are for).  
- Drop Counter highlight when inventory matches a ticket.  
- Day recap: aid value produced, Heat delta, Timer delta, people helped, new contraption.  
- Casual assists: hold-to-strike rhythm, toggle Stress numbers.  
- **Copy banlist:** “your forged ID,” “pass your checkpoint,” “stay undocumented.”

---

## 13. Art Direction

Cramped clandestine basement workshop: amber work lights, CEA hazard posters as irony, ink, metal, plastic molds. First-person prop fidelity over open-world vistas. Satirical bureaucracy in labels and radio chatter. Visual storytelling can show Mateo’s legal life upstairs vs. the illegal aid bench below—citizen by day, forger for others by night.

---

## 14. Tech

**Engine (locked):** **Unity 6 LTS** (Universal Render Pipeline + new Input System).

Godot 4.x 3D remains a viable alternate for a small team and a single authored workshop; the project chose Unity for first-person interaction ecosystem and tooling familiarity.

Not recommended: browser/three.js as production target (FP crafting feel + input suffer); Unreal (overkill for one-room loop).

**Slice architecture:** one Workshop scene, Item ScriptableObject defs (recipe, stress curve, tags), Demand generator, Contraption passives as data, simple save (day, Heat, Timer, rack, unlocks).

---

## 15. Scope Tiers

### Vertical slice
- One workshop; 2 stations (e.g. stamp + press)  
- 4 recipes; Stress/botch; Street Value  
- Drop Counter with escalating 5-day **protection** demand curve  
- Contraption Rack with 3 buffs  
- Shop Heat fail state + Transfer Timer affecting day 5 summary  
- Minimal Night Resolve (one hatch interaction)  
- No Spire finale  

### MVP
- 4–5 stations, 15+ recipes, fuller rack synergies, 15–20 day campaign into phase III, 1 ending  

### Full
- Spire finale, 3 endings, more Night Resolve closets, audio/VO polish, assists, New Day+ modifiers  

---

## 16. Vertical-Slice Milestones

| Milestone | Deliverable |
| --- | --- |
| **M0** | Unity 3D FP controller in workshop blockout; grab blank |
| **M1** | One station loop: strike → value up → botch chance |
| **M2** | Inventory + Drop Counter fulfills one protection demand tag |
| **M3** | Day cycle + escalating quotas (5 days) |
| **M4** | Contraption Rack (3 passives); Shop Heat fail |
| **M5** | Transfer Timer + Night Resolve hatch; day recap (people helped) |
| **M6** | Playtest; tune stress curves; go/no-go MVP |

**Exit criteria:** Players understand Mateo forges **for others**, “one more stamp?” risk, and Shop Heat—without a wall of text; a day finishes in ≤20 minutes; failing Heat and missing a protection quota both feel readable.

---

## 17. Open Questions

1. **Engine:** Locked — **Unity 6 LTS** (URP + Input System).  
2. **Night Resolve:** Keep as a 30–60s hatch drop, or pure workshop with only a results roll?  
3. **Tone limits:** How graphic may botched IDs / family-aid crates / named neighbors at risk be?  
4. **Title:** Public **DeICEer** or fictional-coded name?

---

## 18. Document Status

- **v0.1** — Open-world stealth ARPG (superseded)  
- **v0.2** — Strategy deckbuilder roguelite (superseded; deckbuilder rejected)  
- **v0.3** — First-person workshop crafting / press-your-luck / contraptions / daily quotas  
- **v0.3.1** — Mateo reframed as **citizen** forging **for others**; Heat = shop/network exposure; demands = people to protect + family timer  
- **Next:** Night Resolve shape → implement M0–M6 in Unity; go/no-go MVP
