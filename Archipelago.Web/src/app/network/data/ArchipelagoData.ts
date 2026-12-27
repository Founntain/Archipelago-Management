export interface ArchipelagoData {
  id: string;
  name: string;
  description: string;
  interestCheckStart: Date;
  interestCheckEnd: Date;
  startDate: Date;
  participants: Participant[];
  isStarted: boolean;
  isFinished: boolean;
}

export interface Participant {
  id: string;
  username: string;
  discordId: string;
  avatarHash: string;
  isTetrioSupporter: boolean;
  isStaffMember: boolean;
}
