// Ubacuje mutacije u KOPIJU backend-a. Svaka je isključena dok se njeno ime ne navede u promenljivoj MUT.
// Upotreba: node mutacije.js <putanja-do-kopije-backend-a>
const fs = require('fs');
const path = require('path');
const root = path.resolve(process.argv[2] ?? '');
if (!process.argv[2] || !fs.existsSync(path.join(root, 'Modules/Social'))) throw new Error('Navedi putanju do kopije backend-a.');
for (let dir = root; dir !== path.dirname(dir); dir = path.dirname(dir)) {
  if (fs.existsSync(path.join(dir, '.git'))) throw new Error('Ovo je git repozitorijum, a ne kopija. Ništa nije promenjeno.');
}
process.chdir(root);

const g=k=>`(System.Environment.GetEnvironmentVariable("MUT") ?? "").Split(',').Contains("${k}")`;
function m(f,old,neu){const p='Modules/Social/'+f;let s=fs.readFileSync(p,'utf8');const crlf=s.includes('\r\n');s=s.replace(/\r\n/g,'\n');
 const c=s.split(old).length-1;if(c!==1)throw new Error(f+' count '+c+': '+old);s=s.split(old).join(neu);fs.writeFileSync(p,crlf?s.replace(/\n/g,'\r\n'):s);}
const T='Social.Domain/Trips/Trip.cs',D='Social.Domain/Trips/Destination.cs',R='Social.Infrastructure/Persistence/Trips/TripReadRepository.cs';
m(T,'if (_members.RemoveAll(member => member.UserId == userId) == 0)',`if (_members.RemoveAll(member => member.UserId == userId) == 0 && !${g('LEAVE_NONMEMBER')})`);
m(T,'if (period.StartDate < today)\n            {\n                throw new DomainException("A trip cannot be moved',`if (period.StartDate < today || (${g('MOVE_START_TODAY')} && period.StartDate == today))\n            {\n                throw new DomainException("A trip cannot be moved`);
m(T,'if (period.EndDate < today)',`if (period.EndDate < today || (${g('END_TODAY')} && period.EndDate == today))`);
m(T,'return string.IsNullOrWhiteSpace(name) ? null : name;',`return string.IsNullOrWhiteSpace(name) && !${g('BLANK_NAME')} ? null : name;`);
m(T,'if (Period.StartDate <= today)',`if (Period.StartDate <= today && !${g('CTRL_STARTED')})`);
m(D,'EnsureWithinRange(longitude, MaxLongitude, "longitude");',`EnsureWithinRange(longitude, ${g('LONGITUDE_90')} ? MaxLatitude : MaxLongitude, "longitude");`);
m(D,'if (value < -max || value > max)',`if (value < -max || value > max || (${g('COORD_EDGE')} && System.Math.Abs(value) == max))`);
m('Social.Application/TripInvitations/TripInvitationsService.cs','InviteAsync(trip, userId, inviteeId)',`InviteAsync(trip, ${g('INVITE_AS_OWNER')} ? trip.OwnerId : userId, inviteeId)`);
m(R,`        return _dbContext.Trips
            .Where(trip => trip.Members.Any(member => member.UserId == userId))
            .OrderBy(trip => trip.Period.StartDate)`,`        var onlyOwned = ${g('MINE_ONLY_OWNED')};
        var alwaysCreator = ${g('ALWAYS_CREATOR')};
        var reversed = ${g('MINE_ORDER')};
        var mine = _dbContext.Trips.Where(trip => onlyOwned ? trip.OwnerId == userId : trip.Members.Any(member => member.UserId == userId));
        mine = reversed ? mine.OrderByDescending(trip => trip.Period.StartDate) : mine.OrderBy(trip => trip.Period.StartDate);
        return mine`);
m(R,'trip.OwnerId == userId))','alwaysCreator || trip.OwnerId == userId))');
m(R,`        return _dbContext.Trips
            .Where(trip => trip.Invitations.Any(invitation => invitation.UserId == userId))`,`        var anyInvitee = ${g('ANY_INVITEE')};
        var everyone = ${g('INVITATIONS_OF_ALL')};
        return _dbContext.Trips
            .Where(trip => everyone || trip.Invitations.Any(invitation => anyInvitee || invitation.UserId == userId))`);
