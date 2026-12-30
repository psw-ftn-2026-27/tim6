// Ugrađuje predloženu proveru dužine naziva (najviše 200 znakova) u KOPIJU backend-a.
// Upotreba: node provera-duzine-naziva.js <putanja-do-kopije-backend-a>
const fs = require('fs');
const path = require('path');
const root = path.resolve(process.argv[2] ?? '');
if (!process.argv[2] || !fs.existsSync(path.join(root, 'Modules/Social'))) throw new Error('Navedi putanju do kopije backend-a.');
for (let dir = root; dir !== path.dirname(dir); dir = path.dirname(dir)) {
  if (fs.existsSync(path.join(dir, '.git'))) throw new Error('Ovo je git repozitorijum, a ne kopija. Ništa nije promenjeno.');
}
process.chdir(root);

function replaceOnce(file, pairs) {
  const target = 'Modules/Social/Social.Domain/Trips/' + file;
  let text = fs.readFileSync(target, 'utf8').replace(/\r\n/g, '\n');
  for (const [before, after] of pairs) {
    if (text.split(before).length !== 2) throw new Error(`${file}: očekivano je tačno jedno mesto za "${before}"`);
    text = text.replace(before, () => after);
  }
  fs.writeFileSync(target, text);
}

replaceOnce('Trip.cs', [
  ['{\n    public Guid OwnerId', '{\n    private const int MaxNameLength = 200;\n\n    public Guid OwnerId'],
  ['NormalizeName(string? name)\n    {\n', `NormalizeName(string? name)
    {
        if (name?.Length > MaxNameLength)
        {
            throw new DomainException($"The name of a trip can have at most {MaxNameLength} characters.");
        }

`]
]);
replaceOnce('Destination.cs', [
  ['    private const double MaxLatitude', '    private const int MaxNameLength = 200;\n    private const double MaxLatitude'],
  ['        EnsureWithinRange(latitude,', `        if (name.Length > MaxNameLength)
        {
            throw new DomainException($"The name of a destination can have at most {MaxNameLength} characters.");
        }
        EnsureWithinRange(latitude,`]
]);
