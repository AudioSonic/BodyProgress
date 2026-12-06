export interface UserProfile{
    id: number,
    name: string,
    mailAdress: string,
    dateOfBirth: string,
    profilePicture: string | null,
    height: number,
    startBodyFat: number | 0,
    startBodyWeight: number | 0,
    age: number | 0,
    gender: string,
    beginnDate: string,
    endDate: string,
    weightGoal: number, 
    bodyFatGoal: number | 0
}