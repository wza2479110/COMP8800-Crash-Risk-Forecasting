# Project Extension Proposal
## GeoSpatial Database Implementation - Crash Probability Analysis

**Course:** COMP-8071 Personal Project  
**Project:** GeoSpatial Database Implementation  
**Date:** December 2024  
**Student:** [Your Name]

---

## Executive Summary

This proposal outlines the extension plan for the existing GeoSpatial Database Implementation project. The current system provides basic crash data visualization and management capabilities. This extension will add advanced statistical analysis features, specifically:

1. **Conditional Probability Analysis** for crash occurrence at specific locations in Vancouver
2. **Poisson Distribution Modeling** for predicting crash likelihood over future time periods

The proposed enhancements will transform the system from a data visualization tool into a predictive analytics platform, providing valuable insights for traffic safety analysis.

---

## 1. Current System Analysis

### 1.1 Existing System Overview

The current implementation is an ASP.NET Core MVC web application that provides:

- **Geospatial Data Storage**: PostgreSQL with PostGIS extension for spatial data management
- **Data Visualization**: Interactive map interface using Leaflet.js
- **Basic Filtering**: Filter crashes by year, month, crash type, and location
- **CRUD Operations**: Create, read, update, and delete crash records
- **Spatial Queries**: Geographic boundary box queries for area-based analysis

### 1.2 Current Data Schema

The system manages crash data with the following attributes:

| Field | Type | Description |
|-------|------|-------------|
| `Id` | int | Primary key |
| `Latitude` | double | Geographic latitude |
| `Longitude` | double | Geographic longitude |
| `Location` | string | Location description (e.g., "E KENT AVE N & KINROSS ST") |
| `Municipality` | string | City/region (e.g., "VANCOUVER") |
| `CrashType` | string | Type of crash ("Property Damage Only" / "Casualty") |
| `Month` | string | Month of occurrence |
| `Year` | int | Year of occurrence |
| `CrashCount` | int | Number of crashes at this location |
| `Geom` | Geography | PostGIS geography point |

### 1.3 Data Volume and Coverage

- **Total Records**: Approximately 74,000+ crash records
- **Geographic Coverage**: Lower Mainland, British Columbia (primarily Vancouver)
- **Temporal Coverage**: Data spanning multiple years (at least 2021+)
- **Data Quality**: Structured CSV format with consistent field values

### 1.4 Current Limitations

While the system provides excellent visualization capabilities, it lacks:

- Statistical analysis and probability calculations
- Predictive modeling capabilities
- Advanced conditional probability analysis
- Time-series forecasting

---

## 2. Proposed Extensions

### 2.1 Extension 1: Conditional Probability Analysis

#### 2.1.1 Objective

Calculate the probability of crash occurrence at specified locations in Vancouver based on various conditional factors. This will enable users to:

- Identify high-risk locations
- Understand risk factors contributing to crashes
- Make data-driven decisions for traffic safety improvements

#### 2.1.2 Proposed Features

**A. Location-Based Probability**
```
P(Crash | Location) = Historical crashes at location / Total observation days
```

**B. Conditional Probabilities**
- **Month-based**: `P(Crash | Location, Month)`
- **Crash Type-based**: `P(CrashType | Location)`
- **Combined Conditions**: `P(Crash | Location, Month, CrashType)`

**C. Intersection Analysis**
- Parse `Location` field to identify intersections
- Classify intersection types (2-way, 3-way, 4-way) based on street patterns
- Calculate intersection-specific crash probabilities

#### 2.1.3 Data Availability Assessment

**Available Data:**
- ✅ Geographic coordinates (Latitude, Longitude)
- ✅ Location descriptions
- ✅ Month of occurrence
- ✅ Crash type classification
- ✅ Year of occurrence

**Missing Data (Not Critical for Initial Implementation):**
- ⚠️ Time of day (hour-level granularity)
- ⚠️ Day of week
- ⚠️ Road type classification (parking lot, single-lane, multi-lane)
- ⚠️ Stop sign type (stop, 3-way stop, 4-way stop)
- ⚠️ Traffic volume indicators

**Feasibility Assessment:**
- **Status**: ✅ **Partially Feasible**
- **Rationale**: While some ideal data fields are missing, we can implement a robust probability analysis system using available data. The system can be enhanced later if additional data becomes available.

#### 2.1.4 Implementation Approach

1. **Spatial Query Optimization**
   - Use PostGIS spatial functions (`ST_DWithin`, `ST_Buffer`) for efficient location-based queries
   - Implement radius-based probability calculations
   - Create spatial indexes for performance

2. **Probability Calculation Engine**
   - Develop a `ProbabilityCalculator` service class
   - Implement conditional probability formulas
   - Cache frequently accessed calculations

3. **Location Parsing Module**
   - Extract intersection information from `Location` field
   - Identify road patterns and intersection types
   - Normalize location names for consistent analysis

4. **API Endpoints**
   ```
   GET /api/probability/location?lat={lat}&lon={lon}&radius={radius}
   GET /api/probability/conditional?location={loc}&month={month}&type={type}
   GET /api/probability/intersection?location={loc}
   ```

### 2.2 Extension 2: Poisson Distribution Prediction

#### 2.2.1 Objective

Implement Poisson distribution modeling to predict the likelihood of crash occurrences over future time periods (e.g., next 10 days). This will provide:

- Statistical forecasting capabilities
- Risk assessment for planning purposes
- Data-driven insights for traffic management

#### 2.2.2 Mathematical Foundation

**Poisson Distribution Formula:**
```
P(X = k) = (λ^k × e^(-λ)) / k!
```

Where:
- `λ` (lambda) = Mean rate of accidents per unit time
- `k` = Number of accidents to predict
- `e` = Euler's number (≈ 2.71828)

**Lambda Calculation:**
```
λ = Total accidents / Total observation days
```

**Adjusted Lambda for Time Period:**
```
λ_adjusted = λ × number_of_days
```

#### 2.2.3 Proposed Features

**A. Global Lambda Calculation**
- Calculate overall average crash rate per day
- Consider entire dataset or filtered subsets

**B. Location-Specific Lambda**
- Calculate crash rate for specific geographic areas
- Support radius-based area definitions
- Enable location-specific predictions

**C. Probability Predictions**
- Probability of exactly `k` crashes in next N days
- Probability of at least one crash in next N days
- Probability distribution for range of crash counts

**D. Conditional Poisson Models**
- Month-specific lambda values
- Crash type-specific lambda values
- Combined conditional models

#### 2.2.4 Data Availability Assessment

**Available Data:**
- ✅ Sufficient historical data (74,000+ records)
- ✅ Temporal information (Year, Month)
- ✅ Geographic coordinates
- ✅ Crash counts

**Feasibility Assessment:**
- **Status**: ✅ **Highly Feasible**
- **Rationale**: All required data is available. Poisson distribution is a well-established statistical model that can be directly implemented with existing data.

#### 2.2.5 Implementation Approach

1. **Lambda Calculation Service**
   - `PoissonPredictor` class for all Poisson-related calculations
   - Methods for global and location-specific lambda
   - Support for conditional lambda (by month, type, etc.)

2. **Probability Calculation Engine**
   - Implement Poisson probability formula
   - Factorial calculation for large values
   - Cumulative probability calculations

3. **Prediction API**
   ```
   GET /api/poisson/lambda?lat={lat}&lon={lon}&radius={radius}
   GET /api/poisson/predict?lambda={lambda}&days={days}&k={k}
   GET /api/poisson/distribution?lambda={lambda}&days={days}
   ```

4. **Visualization Components**
   - Probability distribution charts
   - Interactive parameter adjustment
   - Comparison views for different locations

---

## 3. Technical Implementation Plan

### 3.1 Architecture Design

```
┌─────────────────────────────────────────────────────────┐
│                    Presentation Layer                   │
│  (MVC Views + JavaScript/Leaflet.js + Chart.js)        │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                    Controller Layer                      │
│  (CollisionsController + ProbabilityController +         │
│   PoissonController)                                     │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                    Service Layer                          │
│  (ProbabilityCalculator + PoissonPredictor +             │
│   LocationParser)                                        │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                    Data Access Layer                      │
│  (Entity Framework Core + PostGIS)                       │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                    Database Layer                          │
│  (PostgreSQL + PostGIS Extension)                        │
└─────────────────────────────────────────────────────────┘
```

### 3.2 New Components

#### 3.2.1 Service Classes

**ProbabilityCalculator.cs**
```csharp
public class ProbabilityCalculator
{
    // Calculate location-based probability
    public double CalculateLocationProbability(
        double lat, double lon, double radius, 
        string month = null, string crashType = null);
    
    // Calculate conditional probability
    public double CalculateConditionalProbability(
        Dictionary<string, string> conditions);
    
    // Parse intersection information
    public IntersectionInfo ParseIntersection(string location);
}
```

**PoissonPredictor.cs**
```csharp
public class PoissonPredictor
{
    // Calculate lambda (mean rate)
    public double CalculateLambda(double? lat = null, 
        double? lon = null, double radius = 0.001);
    
    // Calculate Poisson probability
    public double PoissonProbability(double lambda, int k, int days);
    
    // Predict distribution for next N days
    public Dictionary<int, double> PredictDistribution(
        double lambda, int days);
    
    // Calculate cumulative probability
    public double CumulativeProbability(double lambda, 
        int minK, int days);
}
```

**LocationParser.cs**
```csharp
public class LocationParser
{
    // Extract intersection information
    public IntersectionInfo ParseLocation(string location);
    
    // Classify intersection type
    public IntersectionType ClassifyIntersection(string location);
    
    // Normalize location names
    public string NormalizeLocation(string location);
}
```

#### 3.2.2 New Controllers

**ProbabilityController.cs**
- Endpoints for probability calculations
- Location-based probability queries
- Conditional probability analysis

**PoissonController.cs**
- Lambda calculation endpoints
- Prediction endpoints
- Distribution visualization data

#### 3.2.3 New Views

- **Probability Analysis Page**: Interactive interface for probability queries
- **Poisson Prediction Page**: Parameter input and visualization
- **Statistics Dashboard**: Overview of key metrics

### 3.3 Database Enhancements

**Spatial Index Optimization:**
```sql
CREATE INDEX IF NOT EXISTS idx_collisions_geom 
ON collisions USING GIST (geom);

CREATE INDEX IF NOT EXISTS idx_collisions_location 
ON collisions (location);

CREATE INDEX IF NOT EXISTS idx_collisions_temporal 
ON collisions (year, month);
```

**Materialized Views (Optional):**
```sql
CREATE MATERIALIZED VIEW mv_location_stats AS
SELECT 
    location,
    COUNT(*) as total_crashes,
    AVG(crash_count) as avg_crash_count,
    COUNT(DISTINCT month) as months_with_crashes
FROM collisions
GROUP BY location;
```

### 3.4 Frontend Enhancements

**Chart.js Integration:**
- Probability distribution charts
- Time-series visualizations
- Comparative analysis charts

**Interactive Map Features:**
- Click-to-query probability
- Heat map overlay for risk areas
- Radius selection tool

---

## 4. Implementation Timeline

### Phase 1: Foundation (Days 1-2)
- [ ] Create service layer structure
- [ ] Implement basic probability calculation methods
- [ ] Set up unit test framework
- [ ] Database index optimization

### Phase 2: Poisson Distribution (Days 3-4)
- [ ] Implement `PoissonPredictor` class
- [ ] Lambda calculation methods
- [ ] Probability calculation engine
- [ ] API endpoints for Poisson predictions

### Phase 3: Conditional Probability (Days 5-7)
- [ ] Implement `ProbabilityCalculator` class
- [ ] Location parsing module
- [ ] Conditional probability formulas
- [ ] API endpoints for probability queries

### Phase 4: Integration & UI (Days 8-10)
- [ ] Create new controller actions
- [ ] Build probability analysis views
- [ ] Implement Poisson prediction interface
- [ ] Add Chart.js visualizations

### Phase 5: Testing & Documentation (Days 11-12)
- [ ] Unit testing
- [ ] Integration testing
- [ ] User documentation
- [ ] Code documentation

**Total Estimated Duration: 12 days**

---

## 5. Expected Outcomes

### 5.1 Functional Outcomes

1. **Probability Analysis System**
   - Users can query crash probability for any location
   - Support for conditional probability queries
   - Intersection-specific risk analysis

2. **Poisson Prediction System**
   - Accurate lambda calculations based on historical data
   - Predictions for future time periods (configurable days)
   - Probability distributions for visualization

3. **Enhanced User Interface**
   - Interactive probability query interface
   - Visual probability distribution charts
   - Map-based probability visualization

### 5.2 Technical Outcomes

1. **Improved System Architecture**
   - Separation of concerns with service layer
   - Reusable statistical calculation components
   - Scalable API design

2. **Performance Optimizations**
   - Spatial index utilization
   - Query optimization for large datasets
   - Caching strategies for frequent calculations

3. **Code Quality**
   - Well-documented codebase
   - Unit test coverage
   - Maintainable architecture

### 5.3 Academic Outcomes

1. **Statistical Analysis Application**
   - Practical implementation of conditional probability
   - Real-world application of Poisson distribution
   - Integration of statistics with geospatial data

2. **Research Contribution**
   - Methodology for crash probability analysis
   - Framework for predictive traffic safety modeling
   - Case study documentation

---

## 6. Risk Assessment and Mitigation

### 6.1 Technical Risks

| Risk | Impact | Probability | Mitigation |
|------|--------|-------------|------------|
| Insufficient data for accurate predictions | Medium | Low | Use available data, clearly document limitations |
| Performance issues with large datasets | Medium | Medium | Implement caching, optimize queries, use indexes |
| Location parsing accuracy | Low | Medium | Use regex patterns, manual validation, fallback options |
| Mathematical calculation errors | High | Low | Unit testing, peer review, reference implementations |

### 6.2 Data Limitations

**Acknowledged Limitations:**
- Missing time-of-day data may limit temporal analysis precision
- Missing day-of-week data prevents weekday/weekend differentiation
- Road type information not directly available (can be inferred from location)

**Mitigation Strategies:**
- Clearly document data limitations in system
- Implement best-effort analysis with available data
- Provide recommendations for data enhancement
- Design system to accommodate future data additions

### 6.3 Scope Management

**In-Scope:**
- Conditional probability calculations with available data
- Poisson distribution implementation
- Basic location parsing and intersection analysis
- Visualization and user interface

**Out-of-Scope (Future Enhancements):**
- Integration with external road data APIs
- Machine learning models
- Real-time data streaming
- Mobile application

---

## 7. Success Criteria

### 7.1 Functional Criteria

- ✅ System calculates location-based crash probabilities accurately
- ✅ Conditional probabilities work for all available data dimensions
- ✅ Poisson distribution predictions are mathematically correct
- ✅ Lambda calculations are accurate and efficient
- ✅ User interface is intuitive and responsive

### 7.2 Performance Criteria

- ✅ Probability queries complete within 2 seconds
- ✅ Poisson calculations complete within 1 second
- ✅ System handles 74,000+ records efficiently
- ✅ Spatial queries utilize PostGIS indexes effectively

### 7.3 Quality Criteria

- ✅ Code follows C# best practices
- ✅ Unit test coverage > 80%
- ✅ API endpoints are well-documented
- ✅ User interface is accessible and user-friendly

---

## 8. Conclusion

This proposal outlines a comprehensive plan to extend the existing GeoSpatial Database Implementation project with advanced statistical analysis capabilities. The proposed extensions are:

1. **Feasible**: Both extensions can be implemented with available data
2. **Valuable**: Provide meaningful insights for traffic safety analysis
3. **Achievable**: Realistic timeline and clear implementation path
4. **Educational**: Demonstrate practical application of statistical methods

The implementation will transform the system from a data visualization tool into a predictive analytics platform, providing both immediate value and a foundation for future enhancements.

---

## 9. References

1. Poisson Distribution - Wikipedia: https://en.wikipedia.org/wiki/Poisson_distribution
2. Conditional Probability - Wikipedia: https://en.wikipedia.org/wiki/Conditional_probability
3. PostGIS Documentation: https://postgis.net/documentation/
4. ASP.NET Core Documentation: https://docs.microsoft.com/en-us/aspnet/core/
5. Assignment I materials (Poisson distribution examples)

---

## Appendix A: Mathematical Formulas

### A.1 Conditional Probability

**Basic Formula:**
```
P(A | B) = P(A ∩ B) / P(B)
```

**Application:**
```
P(Crash | Location, Month) = 
    P(Crash at Location in Month) / P(Crash at Location)
```

### A.2 Poisson Distribution

**Probability Mass Function:**
```
P(X = k) = (λ^k × e^(-λ)) / k!
```

**Cumulative Distribution:**
```
P(X ≤ k) = Σ(i=0 to k) (λ^i × e^(-λ)) / i!
```

**At Least One Event:**
```
P(X ≥ 1) = 1 - P(X = 0) = 1 - e^(-λ)
```

### A.3 Lambda Calculation

**Global Lambda:**
```
λ_global = Total Crashes / Total Days
```

**Location-Specific Lambda:**
```
λ_location = Crashes at Location / (Total Days × Number of Locations)
```

**Adjusted Lambda for Time Period:**
```
λ_adjusted = λ × number_of_days
```

---

## Appendix B: API Endpoint Specifications

### B.1 Probability Endpoints

**GET /api/probability/location**
```
Query Parameters:
  - lat: double (required)
  - lon: double (required)
  - radius: double (optional, default: 0.001)
  - month: string (optional)
  - crashType: string (optional)

Response:
{
  "location": { "lat": 49.25, "lon": -123.1 },
  "probability": 0.0234,
  "totalCrashes": 15,
  "observationDays": 640,
  "conditions": { "month": null, "crashType": null }
}
```

**GET /api/probability/conditional**
```
Query Parameters:
  - location: string (required)
  - month: string (optional)
  - crashType: string (optional)

Response:
{
  "location": "E KENT AVE N & KINROSS ST",
  "baseProbability": 0.015,
  "conditionalProbability": 0.028,
  "conditions": { "month": "November", "crashType": "Casualty" }
}
```

### B.2 Poisson Endpoints

**GET /api/poisson/lambda**
```
Query Parameters:
  - lat: double (optional)
  - lon: double (optional)
  - radius: double (optional, default: 0.001)
  - month: string (optional)

Response:
{
  "lambda": 2.45,
  "totalCrashes": 1568,
  "totalDays": 640,
  "location": { "lat": 49.25, "lon": -123.1 },
  "radius": 0.001
}
```

**GET /api/poisson/predict**
```
Query Parameters:
  - lambda: double (required)
  - days: int (required, default: 10)
  - k: int (optional, if provided returns P(X=k))

Response (if k provided):
{
  "lambda": 2.45,
  "days": 10,
  "k": 5,
  "probability": 0.1234
}

Response (if k not provided - distribution):
{
  "lambda": 2.45,
  "days": 10,
  "distribution": [
    { "k": 0, "probability": 0.0012 },
    { "k": 1, "probability": 0.0123 },
    ...
  ]
}
```

---

**End of Proposal**


