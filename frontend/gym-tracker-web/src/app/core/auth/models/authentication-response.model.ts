import { User } from './user.model';

export interface AuthenticationResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: User;
}
