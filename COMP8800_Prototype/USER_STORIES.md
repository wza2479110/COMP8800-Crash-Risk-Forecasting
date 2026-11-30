# COMP 8800 Prototype — User Stories

**Alex Wang · A00927017 · Database option**  
Approved proposal: Interactive Geospatial Crash Risk Forecasting for Metro Vancouver

Stories below are the **inventive / high-uncertainty** slice of the approved design.  
Historical map, CRUD, and the old constant-window Poisson page already exist from COMP-8071 and are **not** counted as new inventiveness.

Priority: **Must** = this prototype. **Should** = later product work.

---

## Epic A — Evaluation design is not tautological

### US-01  Site identity (Must)
**As a** analyst  
**I want** swapped street names and nearby coordinates treated as one site  
**So that** crash history is not split across duplicate keys.

**Acceptance**
- `"E KENT AVE N & KINROSS ST"` and `"KINROSS ST & E KENT AVE N"` produce the same name.
- Coordinates within ~100 m snap to the same site key.
- Automated test: `U5_swapped_street_order_and_spacing_map_to_one_name`.

### US-02  Site–month–year grain (Must)
**As a** developer  
**I want** rates computed from calendar cells, including months with zero crashes  
**So that** λ is not inflated by “months that already have crashes.”

**Acceptance**
- Denominator for B1 is the full training calendar (`years × 12 × 30 days`), not the count of non-empty months.
- Automated test: `U1_B1_uses_full_calendar_denominator_including_zero_crash_months`.

### US-03  Seasonal rate M1 (Must) — inventive
**As a** planner  
**I want** November expected counts to use November history only  
**So that** a winter-heavy intersection is not ranked the same as a summer-heavy one that has the same yearly total.

**Acceptance**
- Two sites with the **same** three-year total C get the **same** B1 rank.
- Their M1 November ranks **differ**.
- Automated test: `U2_B1_rank_equals_rank_of_C_when_D_is_shared_but_M1_November_differs`.

### US-04  Recency-weighted rate M2 (Must) — inventive
**As a** planner  
**I want** recent years to count more than old years  
**So that** a rising site ranks above a declining site even when lifetime totals match.

**Acceptance**
- Default weights 1, 2, 3 on 2021–2023.
- Rising vs declining fixtures with equal C: M2 order ≠ B1 order.
- Automated test: `U3_M2_weights_reorder_rising_vs_declining_sites_relative_to_B1`.

### US-05  Baselines B1 and B2 (Must)
**As a** reviewer  
**I want** an annual-average baseline and a last-year-same-month baseline  
**So that** M1/M2 are compared with something that is not “rank(C/D) vs rank(C)”.

**Acceptance**
- B1 is documented as a rescaling of C when every site shares D. It is **not** claimed as a new forecast.
- B2 expected November count = November of the last training year only.
- The invalid comparison `rank(C/D)` vs `rank(C)` is **withdrawn** and is not reported as skill.

### US-06  Hold-out MAE / RMSE (Must) — addresses the approved-proposal uncertainty
**As a** reviewer  
**I want** predicted vs actual site counts scored on a later year  
**So that** we can see whether season or recency reduces count error.

**Acceptance**
- Train 2021–2023, test 2024 on the prototype fixtures.
- MAE and RMSE stored for M1, M2, B1, B2.
- A worse MAE than B1 is a valid result (not a product fail).
- Automated test: `E1_mae_and_rmse_are_computed_for_all_four_models_on_november_holdout`.

### US-07  Inspectable prototype report (Must)
**As a** instructor  
**I want** a page/JSON that shows ranking differences and hold-out scores  
**So that** I can see the evaluation design without a finished map UI.

**Acceptance**
- `/Prototype` and `/Prototype/Evaluate` run the planted fixtures.
- Response states that `rank(C/D)` vs `rank(C)` is not skill.

### US-08  Methodology honesty (Must)
**As a** user  
**I want** the product to say what it cannot do  
**So that** Poisson probabilities are not read as operational crash prediction.

**Acceptance**
- No hour / weather / volume claims.
- Poisson PMF is a display formula; skill is MAE/RMSE of counts.

---

## Epic B — Product UI (Should — not required for this prototype drop)

| ID | Story | Notes |
|----|--------|--------|
| US-09 | Dashboard KPIs | Existing home page is a placeholder |
| US-10 | Prediction map with model picker (M1 / M2) | Do not label B1 as “new prediction” |
| US-11 | Location profile | History + selected-model forecast |
| US-12 | CSV export of ranking | Later |
| US-13 | Click-radius query | PostGIS `ST_DWithin`; later |

---

## Mapping to software-engineering practice

| Practice | This prototype |
|----------|----------------|
| User stories + acceptance criteria | This file |
| Automated tests | xUnit, 8 passing tests (`dotnet test CrashForecast.sln`) |
| CI | `.github/workflows/ci.yml` in the code repo |
| Version control | GitHub recommended next; code is in the COMP-8071 project folder |
| QA | Unit tests for the uncertain math **before** wiring 74k-row maps |
