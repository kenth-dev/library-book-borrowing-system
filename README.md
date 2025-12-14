# Library Book Borrowing System - User Manual
## USLT Library Management System

---

## Table of Contents
1. [System Overview](#system-overview)
2. [Login Guide](#login-guide)
3. [Admin User Guide](#admin-user-guide)
4. [Student User Guide](#student-user-guide)
5. [Quick Reference](#quick-reference)

---

## System Overview

The **Library Book Borrowing System** is a desktop application for USLT Library to manage book borrowing, returns, student records, and payment tracking. The system has two user types: **Admin** and **Student**.

### Key Features
- **Book Management**: Add, delete, and search books
- **Student Management**: Add, delete, and search student records
- **Borrowing System**: 3-day borrowing period with automatic due date
- **Return Management**: Track returns and calculate penalties
- **Payment Tracking**: ₱50.00 per day overdue penalty
- **Real-time Search**: Search across all modules

---

## Login Guide

### Step 1: Select User Type
- Click the **"Login as:"** dropdown
- Choose **"Admin"** or **"Student"**

### Step 2: Enter Credentials

**Admin Login:**
- **Username**: `admin`
- **Password**: `uslt`

**Student Login:**
- **Username**: Your USLT email (e.g., `student@uslt.edu`)
- **Password**: `uslt`

### Step 3: Login
- Check **"Show Password"** to view password (optional)
- Click **"Log in"** button

---

## Admin User Guide

### 1. Admin Dashboard - Manage Books

**View Books:**
- All books displayed in data grid with: Title, ISBN, Author, Publisher, Year, Status, Category

**Search Books:**
1. Click search box (placeholder text disappears automatically)
2. Type book title
3. Click 🔍 icon or press Enter
4. Clear search box to show all books

**Add New Book:**
1. Fill in the form:
   - Title, Publisher, Category, Author, Year, ISBN
2. Click **"Add"** button
3. Book added with "Available" status

**Delete Book:**
1. Enter **Book ID** in the field
2. Click **"Delete"** button
3. Confirm deletion

**Navigation:**
- **Manage Students** → Student management
- **View Payments** → Payment records
- **Records** → Borrow/return records
- **Log Out** → Return to login

---

### 2. Manage Students

**View Students:**
- Grid displays: Student ID, First Name, Last Name, Course, Year Level, Contact, Email

**Search Students:**
1. Click search box
2. Enter: Student ID, Name, or Full Name
3. Click 🔍 icon
4. Supports partial matches

**Add Student:**
1. Fill in form:
                   	- First Name, Last Name, Course, Year Level, Contact, Email
2. Click **"Add"** button
3. Email must be unique

**Delete Student:**
1. Enter **Student ID**
2. Click **"Delete"** button
3. Confirm deletion

---

### 3. View Payments

**View Records:**
- Displays: Payment ID, Borrow ID, Student ID, Book ID, Penalty Amount, Amount Paid, Payment Status, Payment Date

**Search Payments:**
1. Click search box
2. Enter: Payment ID, Student ID, or Book ID
3. Click 🔍 icon

**Payment Information:**
- **Penalty Rate**: ₱50.00 per day overdue
- **Status**: `unpaid` or `paid`
- **Example**: 3 days overdue = ₱150.00

---

### 4. Borrow Records

**View Records:**
- Shows: Borrow ID, Book ID, Student ID, Borrow Date, Due Date, Return Date, Status

**Search Records:**
1. Click search box
2. Enter: Borrow ID, Student ID, or Book ID
3. Click 🔍 icon

**Record Status:**
- `borrowed` - Currently borrowed
- `returned` - Book returned
- `overdue` - Past due date

**Borrowing Period:** 3 days (Due Date = Borrow Date + 3 days)

---

## Student User Guide

### 1. Student Dashboard - Borrow Books

**View Books:**
- All books displayed with Status (`Available` or `Borrowed`)

**Search Books:**
1. Click search box (text clears automatically)
2. Type book title
3. Click 🔍 icon

**Preview Book:**
1. Select book from grid
2. Click **"Preview"** button
3. View: Title, Author, Publisher, Year, Category, Status

**Borrow Book:**
1. Select an "Available" book
2. Click **"Borrow"** button
3. Confirm borrowing
4. System shows:
   - Borrow date (today)
   - Due date (3 days later)
5. Book status changes to "Borrowed"

**Important:**
- Borrowing period: 3 days
- Penalty: ₱50.00 per day if overdue
- Must pay penalty before returning overdue books

**Navigation:**
- **Return Book** → Go to return page
- **Log Out** → Return to login

---

### 2. Return Book

**View Borrowed Books:**
- Shows your borrowed books with: Title, Author, Borrow Date, Due Date, Status, Return Status

**Search:**
1. Click search box
2. Enter book title
3. Click 🔍 icon

**View Book Details:**
1. Select book from grid
2. Click **"View"** button
3. Displays:
   - Title, Borrow Date, Due Date, Status, Penalty

**Status Display:**
- `borrowed` - Normal (GREEN)
- `borrowed (Overdue by X day(s))` - Overdue (RED)
- `borrowed (Payment Completed)` - Penalty paid (GREEN)

**Pay Penalty (For Overdue Books):**
1. Select overdue book
2. Click **"View"** to see penalty
3. Click **"Pay"** button
4. Confirm payment:
   - Shows: Book title, Days overdue, Penalty amount
5. Click **"Yes"** to confirm
6. Status updates to "Payment Completed"

**Return Book:**

*For Books NOT Overdue:*
1. Select book
2. Click **"Return"** button
3. Confirm return
4. Book returned successfully

*For OVERDUE Books:*
1. Pay penalty first (see above)
2. Wait for "Payment Completed" status
3. Click **"Return"** button
4. Confirm return

**⚠️ Important: Cannot return overdue books without paying penalty!**

---

## Quick Reference

### Borrowing Rules
| Rule | Details |
|------|---------|
| **Borrowing Period** | 3 days |
| **Penalty Rate** | ₱50.00 per day |
| **Payment Required** | Yes, before return if overdue |

### Login Credentials
| User Type | Username | Password |
|-----------|----------|----------|
| **Admin** | `admin` | `uslt` |
| **Student** | USLT email | `uslt` |

### Search Functionality
| Page | Search By |
|------|-----------|
| Manage Books | Book Title |
| Manage Students | Student ID, Name |
| View Payments | Payment/Student/Book ID |
| Borrow Records | Borrow/Student/Book ID |
| Student Dashboard | Book Title |
| Return Book | Book Title |

### Status Definitions
| Status | Meaning |
|--------|---------|
| **Available** | Book can be borrowed |
| **Borrowed** | Book currently out |
| **borrowed** | Active borrow transaction |
| **returned** | Book returned |
| **overdue** | Past due date |
| **paid** | Penalty settled |
| **unpaid** | Penalty not paid |

### Return Process Flow
Is Book Overdue? ↓ NO → Click "Return" → Confirm → Done ↓ YES → View Penalty → Click "Pay" → Confirm Payment → Click "Return" → Confirm → Done


---

**© 2025 USLT Library Book Borrowing System**  
**University of Saint Louis Tuguegarao**