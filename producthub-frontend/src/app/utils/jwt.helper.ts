import {jwtDecode} from 'jwt-decode';

export function isTokenExpired(token: string): boolean {
  if (!token) return true;

  try {
    const decoded: any = jwtDecode(token); 
    const exp = decoded.exp; 
    const now = Math.floor(Date.now() / 1000); 

    return exp < now; 
  } catch (error) {
    return true; 
  }
}
