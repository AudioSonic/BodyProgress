export interface UserProfile{
    id: number,
    name: string,
    mailAdress: string,
    dateOfBirth: string,
    profilePicture: string | null,
    height: number,
    currentBodyFat: number | 0,
    age: number | 0,
    gender: string,
    beginnDate: string,
    endDate: string,
    weightGoal: number, 
    bodyFatGoal: number | 0
}