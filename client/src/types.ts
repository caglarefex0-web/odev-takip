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
