export interface UserProfile{
    id: number,
    name: string,
    mailAdress: string,
    dateOfBirth: string,
    profilePicture: string | null,
    height: number,
    currentBodyFat: number,
    age: number,
    gender: string,
    beginnDate: string,
    endDate: string,
    weightGoal: number,
    bodyFatGoal: number
}