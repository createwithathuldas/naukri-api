# Naukri Clone — API Endpoints Reference

**Total Endpoints: 62**

---

## Authorization Roles

| Role Token | Description |
|---|---|
| `USER_TOKEN` | Logged-in job seeker (JWT Bearer) |
| `RECRUITER_TOKEN` | Logged-in recruiter (JWT Bearer) |
| `ADMIN_TOKEN` | System admin / sub-admin (JWT Bearer) |
| `NONE` | Public — no auth required |

All protected routes: `Authorization: Bearer <token>` in header.

---

## 1. AUTH ENDPOINTS (8)

---

### POST `/api/auth/register`
**Auth:** NONE

**Input:**
```json
{
  "name": "Athul Das",
  "email": "athul@example.com",
  "password": "Secret@123",
  "mobile": "9876543210",
  "workStatus": "fresher"
}
```
> `workStatus`: `"fresher"` | `"experienced"`

**Output:**
```json
{
  "userId": "u_abc123",
  "token": "eyJhbGci...",
  "message": "Registration successful"
}
```

---

### POST `/api/auth/login`
**Auth:** NONE

**Input:**
```json
{
  "email": "athul@example.com",
  "password": "Secret@123"
}
```

**Output:**
```json
{
  "token": "eyJhbGci...",
  "user": {
    "id": "u_abc123",
    "name": "Athul Das",
    "role": "user"
  }
}
```

---

### POST `/api/auth/login/otp/send`
**Auth:** NONE

**Input:**
```json
{
  "mobile": "9876543210"
}
```

**Output:**
```json
{
  "message": "OTP sent to mobile"
}
```

---

### POST `/api/auth/login/otp/verify`
**Auth:** NONE

**Input:**
```json
{
  "mobile": "9876543210",
  "otp": "483920"
}
```

**Output:**
```json
{
  "token": "eyJhbGci...",
  "user": {
    "id": "u_abc123",
    "name": "Athul Das",
    "role": "user"
  }
}
```

---

### POST `/api/auth/google`
**Auth:** NONE

**Input:**
```json
{
  "googleToken": "ya29.a0AfH6SMB..."
}
```

**Output:**
```json
{
  "token": "eyJhbGci...",
  "user": {
    "id": "u_abc123",
    "name": "Athul Das",
    "role": "user"
  }
}
```

---

### POST `/api/auth/forgot-password`
**Auth:** NONE

**Input:**
```json
{
  "email": "athul@example.com"
}
```

**Output:**
```json
{
  "message": "Password reset link sent to email"
}
```

---

### POST `/api/auth/reset-password`
**Auth:** NONE (uses reset token from email link)

**Input:**
```json
{
  "resetToken": "abc123xyz",
  "newPassword": "NewSecret@456"
}
```

**Output:**
```json
{
  "message": "Password reset successful"
}
```

---

### POST `/api/auth/logout`
**Auth:** USER_TOKEN | RECRUITER_TOKEN | ADMIN_TOKEN

**Input:**
```json
{}
```

**Output:**
```json
{
  "message": "Logged out successfully"
}
```

---

## 2. USER PROFILE ENDPOINTS (7)

---

### GET `/api/user/profile`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "id": "u_abc123",
  "name": "Athul Das",
  "email": "athul@example.com",
  "mobile": "9876543210",
  "photoUrl": "https://cdn.example.com/photos/u_abc123.jpg",
  "resumeUrl": "https://cdn.example.com/resumes/u_abc123.pdf",
  "completionPct": 86,
  "workStatus": "fresher",
  "education": [
    {
      "degree": "MCA",
      "field": "Artificial Intelligence and Machine Learning",
      "institution": "LEAD College of Management",
      "graduationYear": 2026
    }
  ],
  "skills": ["Angular", ".NET", "SQL"],
  "bio": "MCA AI/ML student passionate about software development"
}
```

---

### PUT `/api/user/profile`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "name": "Athul Das",
  "mobile": "9876543210",
  "bio": "Updated bio",
  "skills": ["Angular", ".NET", "SQL", "Python"],
  "education": [
    {
      "degree": "MCA",
      "field": "Artificial Intelligence and Machine Learning",
      "institution": "LEAD College of Management",
      "graduationYear": 2026
    }
  ],
  "languages": ["English", "Malayalam"],
  "location": "Thiruvananthapuram, Kerala"
}
```

**Output:**
```json
{
  "message": "Profile updated successfully",
  "completionPct": 90
}
```

---

### POST `/api/user/profile/photo`
**Auth:** USER_TOKEN

**Input:** `multipart/form-data`
```
photo: <image file>
```

**Output:**
```json
{
  "photoUrl": "https://cdn.example.com/photos/u_abc123.jpg"
}
```

---

### POST `/api/user/profile/resume`
**Auth:** USER_TOKEN

**Input:** `multipart/form-data`
```
resume: <pdf/doc file>
```

**Output:**
```json
{
  "resumeUrl": "https://cdn.example.com/resumes/u_abc123.pdf",
  "message": "Resume uploaded successfully"
}
```

---

### GET `/api/user/profile/performance`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "period": "Last 90 days",
  "searchAppearances": 239,
  "recruiterActions": 29,
  "profileViews": 14,
  "resumeDownloads": 3
}
```

---

### GET `/api/user/notifications`
**Auth:** USER_TOKEN

**Input:** none (query: `?page=1&limit=20`)

**Output:**
```json
{
  "total": 3,
  "notifications": [
    {
      "id": "n_001",
      "type": "recruiter_invite",
      "message": "Recruiter has invited you for MEGA WALK-IN Interview at TMB Bank",
      "source": "Tamilnad Mercantile Bank Careers",
      "timestamp": "2026-06-05T10:30:00Z",
      "read": false
    },
    {
      "id": "n_002",
      "type": "job_recommendation",
      "message": "9 new job recommendations based on your profile",
      "timestamp": "2026-06-05T09:00:00Z",
      "read": false
    },
    {
      "id": "n_003",
      "type": "resume_view",
      "message": "Your resume for job application was viewed",
      "timestamp": "2026-05-11T14:00:00Z",
      "read": true
    }
  ]
}
```

---

### PUT `/api/user/notifications/:id/read`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "message": "Notification marked as read"
}
```

---

## 3. JOBS ENDPOINTS (11)

---

### GET `/api/jobs/search`
**Auth:** NONE (better results with USER_TOKEN)

**Query params:** `?keyword=software+engineer&exp=0-2&location=Bengaluru&jobType=fulltime&page=1&limit=20`

**Output:**
```json
{
  "total": 1240,
  "page": 1,
  "limit": 20,
  "jobs": [
    {
      "id": "j_001",
      "title": "Software Engineer",
      "company": "Akamai",
      "rating": 4.4,
      "location": "Bengaluru, New Delhi",
      "salary": { "min": 600000, "max": 1200000, "currency": "INR" },
      "exp": "0-2 years",
      "applyType": "easy_apply",
      "tags": ["remote", "fulltime"],
      "postedAt": "2026-06-06T00:00:00Z"
    }
  ]
}
```

---

### GET `/api/jobs/:id`
**Auth:** NONE

**Input:** none

**Output:**
```json
{
  "id": "j_001",
  "title": "Software Engineer",
  "company": "Akamai",
  "companyRating": 4.4,
  "companyReviews": 1200,
  "description": "We are looking for a software engineer...",
  "skills": ["JavaScript", "Node.js", "REST APIs"],
  "exp": "0-2 years",
  "salary": { "min": 600000, "max": 1200000, "currency": "INR" },
  "location": "Bengaluru, New Delhi",
  "jobType": "fulltime",
  "applyType": "easy_apply",
  "applyUrl": null,
  "postedAt": "2026-06-06T00:00:00Z",
  "deadline": "2026-07-06T00:00:00Z",
  "recruiter": {
    "id": "r_001",
    "companyName": "Akamai Technologies"
  }
}
```

---

### GET `/api/jobs/recommended`
**Auth:** USER_TOKEN

**Input:** none (query: `?tab=applies&page=1&limit=10`)
> `tab`: `"applies"` | `"software_dev"` | `"data_analytics"` | `"profile"` | `"you_may_like"`

**Output:**
```json
{
  "tab": "applies",
  "total": 12,
  "jobs": [
    {
      "id": "j_001",
      "title": "Software Engineer",
      "company": "Akamai",
      "location": "Bengaluru",
      "applyType": "easy_apply",
      "postedAt": "2026-06-06T00:00:00Z"
    }
  ]
}
```

---

### POST `/api/jobs/:id/apply`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "resumeUrl": "https://cdn.example.com/resumes/u_abc123.pdf",
  "coverNote": "I am excited to apply for this role..."
}
```

**Output:**
```json
{
  "applicationId": "app_001",
  "status": "applied",
  "appliedAt": "2026-06-08T06:00:00Z"
}
```

---

### GET `/api/jobs/categories`
**Auth:** NONE

**Input:** none

**Output:**
```json
{
  "categories": [
    { "name": "Remote", "count": 45000 },
    { "name": "MNC", "count": 32000 },
    { "name": "Engineering", "count": 28000 },
    { "name": "Fortune 500", "count": 15000 },
    { "name": "Fresher", "count": 22000 },
    { "name": "Internship", "count": 18000 },
    { "name": "Software & IT", "count": 60000 }
  ]
}
```

---

### GET `/api/jobs/saved`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "total": 5,
  "savedJobs": [
    {
      "id": "j_002",
      "title": "Full Stack Developer",
      "company": "TCS",
      "location": "Chennai",
      "savedAt": "2026-06-07T12:00:00Z"
    }
  ]
}
```

---

### POST `/api/jobs/:id/save`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "message": "Job saved successfully"
}
```

---

### DELETE `/api/jobs/:id/save`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "message": "Job removed from saved"
}
```

---

### GET `/api/jobs/alerts`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "alerts": [
    {
      "id": "alert_001",
      "keyword": "Software Engineer",
      "location": "Bengaluru",
      "frequency": "daily",
      "createdAt": "2026-05-01T00:00:00Z"
    }
  ]
}
```

---

### POST `/api/jobs/alerts`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "keyword": "Full Stack Developer",
  "location": "Kerala",
  "frequency": "weekly"
}
```
> `frequency`: `"immediate"` | `"daily"` | `"weekly"`

**Output:**
```json
{
  "alertId": "alert_002",
  "message": "Job alert created"
}
```

---

### DELETE `/api/jobs/alerts/:id`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "message": "Alert deleted"
}
```

---

## 4. APPLICATIONS ENDPOINTS (5)

---

### GET `/api/applications`
**Auth:** USER_TOKEN

**Input:** none (query: `?page=1&limit=20`)

**Output:**
```json
{
  "total": 12,
  "applications": [
    {
      "id": "app_001",
      "jobId": "j_001",
      "title": "Software Engineer",
      "company": "Akamai",
      "status": "applied",
      "appliedAt": "2026-06-06T10:00:00Z"
    }
  ]
}
```

---

### GET `/api/applications/:id`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "id": "app_001",
  "jobId": "j_001",
  "jobTitle": "Software Engineer",
  "company": "Akamai",
  "status": "shortlisted",
  "appliedAt": "2026-06-06T10:00:00Z",
  "statusHistory": [
    { "status": "applied", "timestamp": "2026-06-06T10:00:00Z" },
    { "status": "shortlisted", "timestamp": "2026-06-07T09:00:00Z" }
  ],
  "resumeSubmitted": "https://cdn.example.com/resumes/u_abc123.pdf",
  "coverNote": "I am excited..."
}
```

---

### GET `/api/applications/invites`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "total": 1,
  "invites": [
    {
      "jobId": "j_010",
      "title": "Junior Developer",
      "company": "TMB Bank",
      "inviteMessage": "You are invited to a MEGA WALK-IN Interview",
      "location": "Coimbatore",
      "date": "2026-06-15",
      "sentAt": "2026-06-05T10:30:00Z"
    }
  ]
}
```

---

### GET `/api/applications/status-summary`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "applied": 12,
  "shortlisted": 3,
  "interview": 1,
  "offered": 0,
  "rejected": 2
}
```

---

### DELETE `/api/applications/:id`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "message": "Application withdrawn"
}
```

---

## 5. CONTESTS ENDPOINTS (6)

---

### GET `/api/contests`
**Auth:** NONE (enrolled info with USER_TOKEN)

**Input:** none (query: `?status=upcoming|completed|all`)

**Output:**
```json
{
  "total": 4,
  "contests": [
    {
      "id": "c_001",
      "name": "Codequezt #31 - Coding Challenge",
      "type": "coding_contest",
      "rounds": 1,
      "durationMins": 120,
      "date": "2026-06-14",
      "participation": "individual",
      "tags": ["coding", "codequezt"],
      "enrolled": 9029,
      "registrationDeadline": "2026-06-14T18:55:00Z",
      "status": "upcoming",
      "prize": 6000
    },
    {
      "id": "c_002",
      "name": "DataQuezt #1 - SQL and Data Analysis Basics",
      "type": "quiz",
      "rounds": 1,
      "durationMins": 30,
      "date": "2026-06-21",
      "participation": "individual",
      "enrolled": 12355,
      "registrationDeadline": "2026-06-21T18:55:00Z",
      "status": "upcoming"
    }
  ]
}
```

---

### GET `/api/contests/:id`
**Auth:** NONE

**Input:** none

**Output:**
```json
{
  "id": "c_001",
  "name": "Codequezt #31 - Coding Challenge",
  "type": "coding_contest",
  "organizer": "naukri campus",
  "description": "Put your coding skills to the test...",
  "rounds": 1,
  "durationMins": 120,
  "date": "2026-06-14",
  "participation": "individual",
  "tags": ["coding", "codequezt"],
  "enrolled": 9029,
  "registrationDeadline": "2026-06-14T18:55:00Z",
  "status": "upcoming",
  "prizes": {
    "first": 6000,
    "certificates": true
  }
}
```

---

### POST `/api/contests/:id/enroll`
**Auth:** USER_TOKEN

**Input:**
```json
{}
```

**Output:**
```json
{
  "enrollmentId": "enr_001",
  "contestId": "c_001",
  "message": "Enrolled successfully"
}
```

---

### GET `/api/contests/enrolled`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "contests": [
    {
      "contestId": "c_001",
      "name": "Codequezt #31",
      "enrolledAt": "2026-06-08T06:00:00Z",
      "status": "upcoming"
    }
  ]
}
```

---

### GET `/api/contests/:id/result`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "contestId": "c_003",
  "name": "All India NCAT 2026",
  "rank": 142,
  "score": 78,
  "totalParticipants": 5000,
  "percentile": 97.2,
  "certificateUrl": "https://cdn.example.com/certificates/u_abc123_ncat.pdf"
}
```

---

### GET `/api/contests/completed`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "contests": [
    {
      "id": "c_003",
      "name": "All India NCAT 2026",
      "completedAt": "2026-05-26T00:00:00Z",
      "status": "completed"
    },
    {
      "id": "c_004",
      "name": "Techquezt #31 - Tech Behind Everyday Apps",
      "completedAt": "2026-06-07T00:00:00Z",
      "status": "completed"
    }
  ]
}
```

---

## 6. PREPARE ENDPOINTS (8)

---

### GET `/api/prepare/rolesense`
**Auth:** USER_TOKEN (personalized) | NONE (generic)

**Query:** `?degree=BCA&popularity=high`

**Output:**
```json
{
  "roles": [
    {
      "id": "role_001",
      "title": "Audit & Control Trainee",
      "industries": ["All Industries"],
      "avgSalaryLPA": 6,
      "keySkills": ["Analytical", "Critical Thinking", "Accounting", "Attention to Detail"],
      "hiringCompanies": [
        { "name": "Deloitte", "logoUrl": "..." }
      ],
      "popularity": "high"
    },
    {
      "id": "role_002",
      "title": "Software Development Engineer",
      "industries": ["Software Product company"],
      "avgSalaryLPA": 4,
      "keySkills": ["Test Automation", "Manual Testing", "Attention to Detail"],
      "hiringCompanies": [
        { "name": "Sciative", "logoUrl": "..." }
      ],
      "popularity": "medium"
    }
  ]
}
```

---

### POST `/api/prepare/rolesense/readiness-test`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "roleId": "role_002"
}
```

**Output:**
```json
{
  "testId": "test_001",
  "role": "Software Development Engineer",
  "questions": [
    {
      "id": "q_001",
      "text": "What is the difference between unit and integration testing?",
      "type": "mcq",
      "options": ["A...", "B...", "C...", "D..."]
    }
  ],
  "totalQuestions": 20,
  "durationMins": 30
}
```

---

### POST `/api/prepare/ncat/start`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "attemptType": "practice"
}
```
> `attemptType`: `"practice"` | `"official"`

**Output:**
```json
{
  "testId": "ncat_001",
  "sections": [
    { "name": "Quantitative Aptitude", "questions": 20, "durationMins": 20 },
    { "name": "Verbal Ability", "questions": 20, "durationMins": 20 },
    { "name": "Logical Reasoning", "questions": 20, "durationMins": 20 }
  ],
  "totalDurationMins": 60
}
```

---

### POST `/api/prepare/ncat/submit`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "testId": "ncat_001",
  "answers": [
    { "questionId": "q_001", "answer": "B" },
    { "questionId": "q_002", "answer": "D" }
  ],
  "timeTakenSecs": 3240
}
```

**Output:**
```json
{
  "testId": "ncat_001",
  "totalScore": 78,
  "sectionScores": {
    "quantitative": 28,
    "verbal": 25,
    "logical": 25
  },
  "strengths": ["Quantitative Aptitude"],
  "improvements": ["Verbal Ability"],
  "percentile": 82.5
}
```

---

### GET `/api/prepare/expert-speak`
**Auth:** NONE

**Query:** `?page=1&limit=10`

**Output:**
```json
{
  "webinars": [
    {
      "id": "ws_001",
      "title": "How to Build AI Products That Get You Hired for Your First Job!",
      "tags": ["AI Products", "Chatbots"],
      "speaker": {
        "name": "Naivedya Jain",
        "role": "Staff Product Manager, AI Platforms at Walmart"
      },
      "date": "2026-03-23",
      "day": "Monday",
      "time": "6:00 PM - 7:00 PM",
      "recordingUrl": "https://cdn.example.com/webinars/ws_001",
      "status": "completed"
    }
  ]
}
```

---

### GET `/api/prepare/interview-qa`
**Auth:** USER_TOKEN (personalized) | NONE

**Query:** `?page=1&limit=10`

**Output:**
```json
{
  "questions": [
    {
      "id": "iq_001",
      "question": "Tell me about yourself?",
      "readTimeMins": 1,
      "views": 6750
    },
    {
      "id": "iq_002",
      "question": "Why should we hire you?",
      "readTimeMins": 1,
      "views": 7600
    }
  ]
}
```

---

### GET `/api/prepare/interview-qa/:id`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "id": "iq_001",
  "question": "Tell me about yourself?",
  "personalizedAnswer": "As an MCA student specializing in AI/ML...",
  "alternateAnswers": [
    "Generic answer option 1...",
    "Generic answer option 2..."
  ],
  "tips": ["Keep it under 2 minutes", "Focus on professional journey"],
  "views": 6750
}
```

---

### GET `/api/prepare/career-guidance`
**Auth:** NONE

**Query:** `?category=career_management&page=1&limit=10`
> `category`: `"career_management"` | `"hr_interview"` | `"interview_experiences"` | `"learn"`

**Output:**
```json
{
  "articles": [
    {
      "id": "cg_001",
      "title": "How to Become a UI/UX Designer in India",
      "readTimeMins": 8,
      "views": 12270,
      "likes": 1,
      "type": "explained",
      "thumbnailUrl": "https://cdn.example.com/articles/cg_001.jpg",
      "tags": ["Career management"],
      "publishedAt": "2026-06-01"
    }
  ]
}
```

---

## 7. RESUME ENDPOINTS (3)

---

### GET `/api/resume/templates`
**Auth:** USER_TOKEN

**Input:** none

**Output:**
```json
{
  "templates": [
    {
      "id": "tmpl_001",
      "name": "Varsha Gupta",
      "style": "modern",
      "previewUrl": "https://cdn.example.com/templates/tmpl_001_preview.jpg"
    },
    {
      "id": "tmpl_002",
      "name": "Amit Jain",
      "style": "minimal",
      "previewUrl": "https://cdn.example.com/templates/tmpl_002_preview.jpg"
    }
  ],
  "totalDownloads": 340000
}
```

---

### POST `/api/resume/generate`
**Auth:** USER_TOKEN

**Input:**
```json
{
  "templateId": "tmpl_001",
  "profileData": {
    "name": "Athul Das",
    "email": "athul@example.com",
    "mobile": "9876543210",
    "education": [...],
    "skills": [...],
    "experience": [],
    "projects": [...]
  }
}
```

**Output:**
```json
{
  "resumeId": "res_001",
  "resumeUrl": "https://cdn.example.com/generated/res_001.pdf",
  "message": "Resume generated successfully"
}
```

---

### GET `/api/resume/download/:id`
**Auth:** USER_TOKEN

**Input:** none

**Output:** Binary PDF file stream
```
Content-Type: application/pdf
Content-Disposition: attachment; filename="resume_athul_das.pdf"
```

---

## 8. RECRUITER AUTH & PROFILE ENDPOINTS (4)

---

### POST `/api/recruiter/register`
**Auth:** NONE

**Input:**
```json
{
  "companyName": "TechCorp India Pvt Ltd",
  "contactName": "Ravi Kumar",
  "email": "ravi@techcorp.com",
  "password": "Recruiter@123",
  "mobile": "9123456789",
  "designation": "HR Manager",
  "companySize": "501-1000",
  "industry": "IT Services & Consulting"
}
```

**Output:**
```json
{
  "recruiterId": "r_001",
  "token": "eyJhbGci...",
  "message": "Recruiter account created. Pending verification."
}
```

---

### POST `/api/recruiter/login`
**Auth:** NONE

**Input:**
```json
{
  "email": "ravi@techcorp.com",
  "password": "Recruiter@123"
}
```

**Output:**
```json
{
  "token": "eyJhbGci...",
  "recruiter": {
    "id": "r_001",
    "companyName": "TechCorp India Pvt Ltd",
    "contactName": "Ravi Kumar",
    "plan": "basic"
  }
}
```

---

### GET `/api/recruiter/profile`
**Auth:** RECRUITER_TOKEN

**Input:** none

**Output:**
```json
{
  "id": "r_001",
  "companyName": "TechCorp India Pvt Ltd",
  "contactName": "Ravi Kumar",
  "email": "ravi@techcorp.com",
  "mobile": "9123456789",
  "designation": "HR Manager",
  "industry": "IT Services & Consulting",
  "companySize": "501-1000",
  "plan": "basic",
  "verified": true
}
```

---

### PUT `/api/recruiter/profile`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "contactName": "Ravi Kumar",
  "designation": "Senior HR Manager",
  "companyDescription": "We build enterprise software...",
  "website": "https://techcorp.com"
}
```

**Output:**
```json
{
  "message": "Recruiter profile updated"
}
```

---

## 9. RECRUITER JOBS ENDPOINTS (8)

---

### GET `/api/recruiter/jobs`
**Auth:** RECRUITER_TOKEN

**Query:** `?status=active|closed|all&page=1&limit=20`

**Output:**
```json
{
  "total": 5,
  "jobs": [
    {
      "id": "j_rk_001",
      "title": "Full Stack Developer",
      "status": "active",
      "totalApplicants": 47,
      "newApplicants": 8,
      "postedAt": "2026-06-01T00:00:00Z",
      "deadline": "2026-07-01T00:00:00Z"
    }
  ]
}
```

---

### POST `/api/recruiter/jobs`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "title": "Full Stack Developer",
  "description": "We are hiring a full stack developer...",
  "skills": ["Angular", ".NET", "SQL Server"],
  "experience": { "min": 0, "max": 2 },
  "location": "Bengaluru",
  "salary": { "min": 400000, "max": 800000, "currency": "INR", "disclosed": true },
  "jobType": "fulltime",
  "workMode": "hybrid",
  "applyType": "easy_apply",
  "applyUrl": null,
  "vacancies": 3,
  "deadline": "2026-07-01T00:00:00Z"
}
```
> `applyType`: `"easy_apply"` | `"website_apply"`
> If `"website_apply"`: `applyUrl` required

**Output:**
```json
{
  "jobId": "j_rk_001",
  "status": "active",
  "message": "Job posted successfully"
}
```

---

### GET `/api/recruiter/jobs/:id`
**Auth:** RECRUITER_TOKEN

**Input:** none

**Output:**
```json
{
  "id": "j_rk_001",
  "title": "Full Stack Developer",
  "description": "...",
  "skills": ["Angular", ".NET"],
  "experience": { "min": 0, "max": 2 },
  "location": "Bengaluru",
  "salary": { "min": 400000, "max": 800000 },
  "status": "active",
  "totalApplicants": 47,
  "applyType": "easy_apply",
  "postedAt": "2026-06-01T00:00:00Z"
}
```

---

### PUT `/api/recruiter/jobs/:id`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "title": "Senior Full Stack Developer",
  "experience": { "min": 1, "max": 3 },
  "vacancies": 5
}
```

**Output:**
```json
{
  "message": "Job updated successfully"
}
```

---

### DELETE `/api/recruiter/jobs/:id`
**Auth:** RECRUITER_TOKEN

**Input:** none

**Output:**
```json
{
  "message": "Job deleted successfully"
}
```

---

### POST `/api/recruiter/jobs/:id/close`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "reason": "Position filled"
}
```

**Output:**
```json
{
  "jobId": "j_rk_001",
  "status": "closed",
  "message": "Job closed"
}
```

---

### POST `/api/recruiter/jobs/:id/repost`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "newDeadline": "2026-08-01T00:00:00Z"
}
```

**Output:**
```json
{
  "newJobId": "j_rk_002",
  "message": "Job reposted successfully"
}
```

---

### GET `/api/recruiter/jobs/:id/applicants`
**Auth:** RECRUITER_TOKEN

**Query:** `?status=all|applied|shortlisted|interview|offered|rejected&page=1&limit=20&sortBy=appliedAt`

**Output:**
```json
{
  "jobId": "j_rk_001",
  "total": 47,
  "applicants": [
    {
      "applicationId": "app_001",
      "userId": "u_abc123",
      "name": "Athul Das",
      "photo": "https://cdn.example.com/photos/u_abc123.jpg",
      "currentRole": "MCA Student",
      "education": "MCA - AI/ML, LEAD College",
      "experience": "0 years",
      "skills": ["Angular", ".NET", "SQL"],
      "location": "Thiruvananthapuram, Kerala",
      "resumeUrl": "https://cdn.example.com/resumes/u_abc123.pdf",
      "status": "applied",
      "appliedAt": "2026-06-06T10:00:00Z"
    }
  ]
}
```

---

## 10. RECRUITER APPLICANT MANAGEMENT ENDPOINTS (7)

---

### PUT `/api/recruiter/applicants/:applicationId/status`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "status": "shortlisted",
  "note": "Strong Angular background, proceed to next round"
}
```
> `status`: `"shortlisted"` | `"interview"` | `"offered"` | `"rejected"`

**Output:**
```json
{
  "applicationId": "app_001",
  "status": "shortlisted",
  "updatedAt": "2026-06-08T08:00:00Z"
}
```

---

### GET `/api/recruiter/applicants/:applicationId`
**Auth:** RECRUITER_TOKEN

**Input:** none

**Output:**
```json
{
  "applicationId": "app_001",
  "userId": "u_abc123",
  "name": "Athul Das",
  "email": "athul@example.com",
  "mobile": "9876543210",
  "photo": "https://cdn.example.com/photos/u_abc123.jpg",
  "resumeUrl": "https://cdn.example.com/resumes/u_abc123.pdf",
  "skills": ["Angular", ".NET", "SQL"],
  "education": [...],
  "experience": [],
  "projects": [...],
  "status": "shortlisted",
  "appliedAt": "2026-06-06T10:00:00Z",
  "coverNote": "I am excited to apply..."
}
```

---

### POST `/api/recruiter/applicants/:applicationId/contact`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "type": "message",
  "message": "Congratulations! You have been shortlisted. Please attend an interview on June 15th.",
  "interviewDetails": {
    "date": "2026-06-15",
    "time": "10:00 AM",
    "mode": "in_person",
    "location": "TechCorp Office, Bengaluru"
  }
}
```
> `type`: `"message"` | `"invite"`

**Output:**
```json
{
  "messageId": "msg_001",
  "message": "Message sent to applicant"
}
```

---

### GET `/api/recruiter/applicants/:applicationId/resume`
**Auth:** RECRUITER_TOKEN

**Input:** none

**Output:** Binary PDF file stream
```
Content-Type: application/pdf
Content-Disposition: attachment; filename="resume_athul_das.pdf"
```

---

### GET `/api/recruiter/dashboard`
**Auth:** RECRUITER_TOKEN

**Input:** none

**Output:**
```json
{
  "activeJobs": 3,
  "totalApplicants": 124,
  "newApplicationsToday": 8,
  "shortlisted": 12,
  "interviewScheduled": 4,
  "profileViewsThisMonth": 340,
  "topPerformingJob": {
    "id": "j_rk_001",
    "title": "Full Stack Developer",
    "applicants": 47
  }
}
```

---

### GET `/api/recruiter/notifications`
**Auth:** RECRUITER_TOKEN

**Input:** none (query: `?page=1&limit=20`)

**Output:**
```json
{
  "notifications": [
    {
      "id": "rn_001",
      "type": "new_application",
      "message": "New application received for Full Stack Developer",
      "applicantName": "Athul Das",
      "jobId": "j_rk_001",
      "timestamp": "2026-06-08T06:30:00Z",
      "read": false
    }
  ]
}
```

---

### POST `/api/recruiter/applicants/invite`
**Auth:** RECRUITER_TOKEN

**Input:**
```json
{
  "userIds": ["u_abc123", "u_def456"],
  "jobId": "j_rk_001",
  "inviteMessage": "You are invited to apply for the Full Stack Developer position at TechCorp.",
  "walkinDetails": {
    "date": "2026-06-20",
    "time": "9:00 AM - 5:00 PM",
    "location": "TechCorp Office, Bengaluru"
  }
}
```

**Output:**
```json
{
  "sent": 2,
  "failed": 0,
  "message": "Invitations sent successfully"
}
```

---

## 11. ADMIN ENDPOINTS (5)

---

### GET `/api/admin/users`
**Auth:** ADMIN_TOKEN

**Query:** `?role=user|recruiter|all&status=active|banned&page=1&limit=50`

**Output:**
```json
{
  "total": 12500,
  "users": [
    {
      "id": "u_abc123",
      "name": "Athul Das",
      "email": "athul@example.com",
      "role": "user",
      "status": "active",
      "joinedAt": "2026-01-15T00:00:00Z",
      "lastActive": "2026-06-08T06:00:00Z"
    }
  ]
}
```

---

### PUT `/api/admin/users/:id/status`
**Auth:** ADMIN_TOKEN

**Input:**
```json
{
  "status": "banned",
  "reason": "Fraudulent activity detected"
}
```
> `status`: `"active"` | `"banned"` | `"suspended"`

**Output:**
```json
{
  "userId": "u_abc123",
  "status": "banned",
  "message": "User status updated"
}
```

---

### GET `/api/admin/jobs`
**Auth:** ADMIN_TOKEN

**Query:** `?status=pending|approved|rejected|all&page=1&limit=50`

**Output:**
```json
{
  "total": 5432,
  "jobs": [
    {
      "id": "j_001",
      "title": "Full Stack Developer",
      "recruiterCompany": "TechCorp India",
      "status": "approved",
      "applicants": 47,
      "postedAt": "2026-06-01T00:00:00Z",
      "flagged": false
    }
  ]
}
```

---

### PUT `/api/admin/jobs/:id/status`
**Auth:** ADMIN_TOKEN

**Input:**
```json
{
  "status": "removed",
  "reason": "Violates platform guidelines"
}
```
> `status`: `"approved"` | `"rejected"` | `"removed"`

**Output:**
```json
{
  "jobId": "j_001",
  "status": "removed",
  "message": "Job status updated"
}
```

---

### GET `/api/admin/analytics`
**Auth:** ADMIN_TOKEN

**Input:** none (query: `?period=7d|30d|90d|all`)

**Output:**
```json
{
  "period": "30d",
  "totalUsers": 125000,
  "newUsersThisPeriod": 4200,
  "totalRecruiters": 8500,
  "activeRecruiters": 2100,
  "totalJobs": 54320,
  "activeJobs": 12400,
  "totalApplications": 380000,
  "applicationsThisPeriod": 42000,
  "contestParticipants": 21384,
  "topRoles": ["Software Engineer", "Data Analyst", "Business Analyst"],
  "topLocations": ["Bengaluru", "Hyderabad", "Mumbai", "Chennai", "Noida"]
}
```

---

## Endpoint Count Summary

| Group | Count |
|---|---|
| Auth | 8 |
| User Profile | 7 |
| Jobs | 11 |
| Applications | 5 |
| Contests | 6 |
| Prepare | 8 |
| Resume | 3 |
| Recruiter Auth & Profile | 4 |
| Recruiter Jobs | 8 |
| Recruiter Applicant Mgmt | 7 |
| Admin | 5 |
| **TOTAL** | **62** |

---

## Auth Summary

| Endpoint Group | Auth Required | Token Type |
|---|---|---|
| Auth (register/login) | No | NONE |
| Auth (logout) | Yes | Any role token |
| User Profile | Yes | USER_TOKEN |
| Jobs (search/detail/categories) | No | NONE |
| Jobs (apply/save/alerts) | Yes | USER_TOKEN |
| Applications | Yes | USER_TOKEN |
| Contests (list/detail) | No | NONE |
| Contests (enroll/result) | Yes | USER_TOKEN |
| Prepare (most) | No | NONE |
| Prepare (personalized QA) | Yes | USER_TOKEN |
| Resume | Yes | USER_TOKEN |
| Recruiter (all) | Yes | RECRUITER_TOKEN |
| Admin (all) | Yes | ADMIN_TOKEN |
