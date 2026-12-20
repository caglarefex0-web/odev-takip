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
