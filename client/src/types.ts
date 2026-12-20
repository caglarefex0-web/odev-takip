export type ClassSummary = {
  id: number
  name: string
  description: string | null
  teacherName: string
  studentCount: number
  joinCode: string | null
}

export type StudentInfo = {
  id: string
  fullName: string
  email: string
  joinedAt: string
}

export type Assignment = {
  id: number
  classroomId: number
  className: string
  title: string
  description: string | null
  dueAt: string
  createdAt: string
  attachmentFileName: string | null
  isOwner: boolean
  mySubmittedAt: string | null
  myGrade: number | null
  submittedCount: number | null
  studentCount: number | null
}

export type MySubmission = {
  id: number
  fileName: string
  note: string | null
  submittedAt: string
  isLate: boolean
  grade: number | null
  feedback: string | null
  gradedAt: string | null
}

export type SubmissionStatus = 'submitted' | 'late' | 'missing'

export type SubmissionRow = {
  studentId: string
  studentName: string
  studentEmail: string
  status: SubmissionStatus
  submissionId: number | null
  fileName: string | null
  note: string | null
  submittedAt: string | null
  grade: number | null
  feedback: string | null
}

export type SubmissionsOverview = {
  assignmentId: number
  title: string
  dueAt: string
  studentCount: number
  submittedCount: number
  lateCount: number
  rows: SubmissionRow[]
}

export type ClassDetail = {
  id: number
  name: string
  description: string | null
  teacherName: string
  isOwner: boolean
  joinCode: string | null
  studentCount: number
  students: StudentInfo[]
}
