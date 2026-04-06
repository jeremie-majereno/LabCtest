-- ============================================================
--  Course Management System — Seed Data
--  Run with: sqlite3 coursemanagement.db < seed.sql
-- ============================================================

-- ─── Students ─────────────────────────────────────────────
INSERT INTO Students (FirstName, LastName, Email, Phone, DateOfBirth, EnrolledAt) VALUES
('James',   'Anderson',  'james.anderson@email.com',  '514-201-1001', '2000-03-15', '2024-09-01'),
('Emma',    'Thompson',  'emma.thompson@email.com',   '514-201-1002', '2001-07-22', '2024-09-01'),
('Liam',    'Martinez',  'liam.martinez@email.com',   '514-201-1003', '1999-11-08', '2024-09-01'),
('Olivia',  'Johnson',   'olivia.johnson@email.com',  '514-201-1004', '2002-01-30', '2024-09-01'),
('Noah',    'Williams',  'noah.williams@email.com',   '514-201-1005', '2000-06-14', '2024-09-01'),
('Sophia',  'Brown',     'sophia.brown@email.com',    '514-201-1006', '2001-09-03', '2025-01-15'),
('Lucas',   'Davis',     'lucas.davis@email.com',     '514-201-1007', '1998-12-19', '2025-01-15'),
('Mia',     'Garcia',    'mia.garcia@email.com',      '514-201-1008', '2002-04-25', '2025-01-15'),
('Ethan',   'Wilson',    'ethan.wilson@email.com',    '514-201-1009', '2000-08-11', '2025-01-15'),
('Ava',     'Moore',     'ava.moore@email.com',       '514-201-1010', '2001-02-17', '2025-01-15');

-- ─── Courses ──────────────────────────────────────────────
INSERT INTO Courses (Title, Code, Description, Credits, Instructor, MaxCapacity, StartDate, EndDate, IsActive) VALUES
('Introduction to Programming',     'CS101', 'Learn the fundamentals of programming using Python. Variables, loops, functions and more.', 3, 'Prof. Sarah Lee',    30, '2025-01-13', '2025-04-30', 1),
('Web Development Fundamentals',    'CS201', 'HTML, CSS, JavaScript and responsive design basics.',                                       3, 'Prof. Mark Chen',    25, '2025-01-13', '2025-04-30', 1),
('Database Systems',                'CS301', 'Relational databases, SQL, normalization and transactions.',                                4, 'Prof. Anna Dubois',  20, '2025-01-13', '2025-04-30', 1),
('Data Structures & Algorithms',    'CS302', 'Arrays, linked lists, trees, sorting and searching algorithms.',                           4, 'Prof. James Park',   20, '2025-01-13', '2025-04-30', 1),
('Software Engineering',            'CS401', 'Agile methodology, design patterns, testing and project management.',                      3, 'Prof. Lisa Roy',     25, '2025-01-13', '2025-04-30', 1),
('Machine Learning Basics',         'CS450', 'Supervised and unsupervised learning, neural networks introduction.',                      4, 'Prof. Omar Khalid',  15, '2025-01-13', '2025-04-30', 1),
('Operating Systems',               'CS350', 'Processes, threads, memory management and file systems.',                                  4, 'Prof. Sarah Lee',    20, '2025-09-01', '2025-12-15', 1),
('Networking Fundamentals',         'CS250', 'TCP/IP, DNS, HTTP protocols and network security basics.',                                 3, 'Prof. Mark Chen',    25, '2024-09-02', '2024-12-20', 0);

-- ─── Enrollments ──────────────────────────────────────────
-- Status: 0=Active, 1=Completed, 2=Dropped, 3=Pending
INSERT INTO Enrollments (StudentId, CourseId, EnrolledAt, Grade, Notes, Status) VALUES
-- James Anderson
(1, 1, '2025-01-13', 85.5, 'Strong performance in assignments', 1),
(1, 2, '2025-01-13', 78.0, NULL, 1),
(1, 3, '2025-01-13', NULL, NULL, 0),

-- Emma Thompson
(2, 1, '2025-01-13', 92.0, 'Top of the class', 1),
(2, 3, '2025-01-13', 88.5, NULL, 1),
(2, 4, '2025-01-13', NULL, NULL, 0),

-- Liam Martinez
(3, 2, '2025-01-13', 55.0, 'Needs improvement', 1),
(3, 4, '2025-01-13', 70.0, NULL, 1),
(3, 5, '2025-01-13', NULL, NULL, 2),

-- Olivia Johnson
(4, 1, '2025-01-13', 95.0, 'Excellent work throughout', 1),
(4, 2, '2025-01-13', 91.0, NULL, 1),
(4, 5, '2025-01-13', NULL, NULL, 0),
(4, 6, '2025-01-13', NULL, 'Waitlisted initially', 3),

-- Noah Williams
(5, 3, '2025-01-13', 72.5, NULL, 1),
(5, 4, '2025-01-13', 68.0, NULL, 1),
(5, 6, '2025-01-13', NULL, NULL, 0),

-- Sophia Brown
(6, 1, '2025-01-15', NULL, NULL, 0),
(6, 2, '2025-01-15', NULL, NULL, 0),
(6, 5, '2025-01-15', NULL, NULL, 0),

-- Lucas Davis
(7, 4, '2025-01-15', NULL, NULL, 0),
(7, 5, '2025-01-15', NULL, NULL, 0),

-- Mia Garcia
(8, 1, '2025-01-15', NULL, NULL, 0),
(8, 6, '2025-01-15', NULL, 'Very motivated student', 0),

-- Ethan Wilson
(9, 2, '2025-01-15', NULL, NULL, 0),
(9, 3, '2025-01-15', NULL, NULL, 0),
(9, 4, '2025-01-15', NULL, NULL, 0),

-- Ava Moore
(10, 1, '2025-01-15', NULL, NULL, 0),
(10, 5, '2025-01-15', NULL, NULL, 0),
(10, 6, '2025-01-15', NULL, NULL, 3);

-- ─── Record Types (Stage 3) ────────────────────────────────
INSERT INTO RecordTypes (Name, Description, CreatedAt) VALUES
('Event',     'Campus events and activities',         '2025-01-01 00:00:00'),
('Equipment', 'Lab and classroom equipment tracking', '2025-01-01 00:00:00');

-- ─── Record Type Fields ────────────────────────────────────
-- Event fields
INSERT INTO RecordTypeFields (RecordTypeId, FieldName, FieldDataType, IsRequired, DisplayOrder) VALUES
(1, 'Title',       'string', 1, 0),
(1, 'Date',        'date',   1, 1),
(1, 'Location',    'string', 1, 2),
(1, 'Description', 'string', 0, 3),
(1, 'Online',      'bool',   0, 4),
(1, 'MaxAttendees','int',    0, 5);

-- Equipment fields
INSERT INTO RecordTypeFields (RecordTypeId, FieldName, FieldDataType, IsRequired, DisplayOrder) VALUES
(2, 'Name',         'string', 1, 0),
(2, 'SerialNumber', 'string', 1, 1),
(2, 'PurchaseDate', 'date',   0, 2),
(2, 'Available',    'bool',   1, 3),
(2, 'Quantity',     'int',    1, 4);

-- ─── Records ──────────────────────────────────────────────
INSERT INTO Records (RecordTypeId, CreatedAt) VALUES
(1, '2025-01-10 00:00:00'),
(1, '2025-01-10 00:00:00'),
(2, '2025-01-10 00:00:00'),
(2, '2025-01-10 00:00:00');

-- ─── Record Field Values ───────────────────────────────────
-- Record 1 (Event: Hackathon)
INSERT INTO RecordFieldValues (RecordId, RecordTypeFieldId, Value) VALUES
(1, 1, 'Spring Hackathon 2025'),
(1, 2, '2025-03-15'),
(1, 3, 'Room A-101'),
(1, 4, '24-hour coding competition open to all students'),
(1, 5, 'false'),
(1, 6, '50');

-- Record 2 (Event: Guest Lecture)
INSERT INTO RecordFieldValues (RecordId, RecordTypeFieldId, Value) VALUES
(2, 1, 'AI in Industry — Guest Lecture'),
(2, 2, '2025-02-20'),
(2, 3, 'Auditorium B'),
(2, 4, 'Industry professionals share their experience with AI tools'),
(2, 5, 'true'),
(2, 6, '200');

-- Record 3 (Equipment: MacBook)
INSERT INTO RecordFieldValues (RecordId, RecordTypeFieldId, Value) VALUES
(3, 7,  'MacBook Pro 14"'),
(3, 8,  'SN-2024-MBP-001'),
(3, 9,  '2024-08-15'),
(3, 10, 'true'),
(3, 11, '10');

-- Record 4 (Equipment: Projector)
INSERT INTO RecordFieldValues (RecordId, RecordTypeFieldId, Value) VALUES
(4, 7,  'Epson Projector XL'),
(4, 8,  'SN-2023-PROJ-005'),
(4, 9,  '2023-05-01'),
(4, 10, 'false'),
(4, 11, '3');
