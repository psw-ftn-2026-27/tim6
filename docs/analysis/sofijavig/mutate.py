import json, re, subprocess, sys
from pathlib import Path

ROOT = Path(sys.argv[1])  # worktree backend folder
D = ROOT / "Modules/Games/Games.Domain"
OUT = Path(sys.argv[2])
ONLY = sys.argv[3].split(",") if len(sys.argv) > 3 else None

MUTANTS = [
    ("1", "GroupHuntRuns/GroupHuntRun.cs",
     "        _arrivals.RemoveAll(arrival => arrival.TouristId == touristId);\n", ""),
    ("2", "TeamInvitations/TeamInviter.cs",
     "        if (!team.IsMember(inviterId))\n        {\n            throw new DomainException(\"Only a member of the team can invite it.\");\n        }\n", ""),
    ("3", "TeamInvitations/TeamInviter.cs",
     "        EnsureFree(inviterId, null, commitmentsOfInviter, progressOfInviter, now);\n", ""),
    ("4", "TeamInvitations/TeamInviter.cs",
     "        var busy = invitation.AcceptorIds()\n            .Where(touristId => ReasonNotFree(touristId, invitation.Id, commitmentsOfAcceptors, null, now) is not null)\n            .ToList();\n",
     "        var busy = new List<Guid>();\n"),
    ("5", "TeamInvitations/TeamInviter.cs",
     "        hunt.EnsureAcceptsPlayers();\n", ""),
    ("6", "TeamInvitations/TeamInvitation.cs",
     "        _responses.Add(new InvitationResponse(touristId, false, now));\n        Version++;\n    }\n\n    // The team stopped existing",
     "        _responses.Add(new InvitationResponse(touristId, false, now));\n    }\n\n    // The team stopped existing"),
    ("7", "TeamOffers/TeamOffer.cs",
     "        if (run.Status != GroupHuntRunStatus.Succeeded || run.CompletedAt is null)\n        {\n            throw new DomainException(\"A team can be offered only after a successful group hunt.\");\n        }\n", ""),
    ("7b", "TeamOffers/TeamOffer.cs",
     "        if (run.Status != GroupHuntRunStatus.Succeeded || run.CompletedAt is null)\n        {\n            throw new DomainException(\"A team can be offered only after a successful group hunt.\");\n        }\n\n        RunId = run.Id;\n        HuntName = huntName;\n        _runMembers.AddRange(run.Members);\n        HuntCompletedAt = run.CompletedAt.Value;",
     "        RunId = run.Id;\n        HuntName = huntName;\n        _runMembers.AddRange(run.Members);\n        HuntCompletedAt = run.CompletedAt!.Value;"),
    ("7c", "TeamOffers/TeamOffer.cs",
     "if (run.Status != GroupHuntRunStatus.Succeeded || run.CompletedAt is null)",
     "if (run.CompletedAt is null)"),
    ("8", "TeamOffers/TeamOffer.cs", "return now <= ClosesAt;", "return now < ClosesAt;"),
    ("9", "GroupHuntRuns/Arrival.cs", "return now - ArrivedAt <= ValidFor;", "return now - ArrivedAt < ValidFor;"),
    ("10", "TeamInvitations/TeamInvitation.cs", "if (now >= ExpiresAt)", "if (now > ExpiresAt)"),
    ("11", "TeamOffers/TeamFormer.cs",
     "if (CountTeams(teams, touristId) >= Team.MaxTeamsPerTourist)",
     "if (CountTeams(teams, touristId) > Team.MaxTeamsPerTourist)"),
    ("12", "HuntWaitingRooms/HuntWaitingRoom.cs",
     "        if (counted.Count < MinGroupSize && FormationDeadline is not null)\n        {\n            FormationDeadline = null;\n            return WaitingRoomOutcome.DeadlineCancelled;\n        }\n", ""),
]

results = json.loads(OUT.read_text()) if OUT.exists() else {}
for mid, rel, old, new in MUTANTS:
    if ONLY and mid not in ONLY:
        continue
    path = D / rel
    text = path.read_text(encoding="utf-8")
    count = text.count(old)
    if count != 1:
        results[mid] = {"error": f"pattern found {count} times"}
        OUT.write_text(json.dumps(results, indent=2, ensure_ascii=False))
        continue
    path.write_text(text.replace(old, new), encoding="utf-8", newline="")
    diff = subprocess.run(["git", "diff", "--stat"], cwd=ROOT, capture_output=True, text=True).stdout.strip()
    try:
        proc = subprocess.run(
            ["dotnet", "test", "Modules/Games/Games.Tests/Games.Tests.csproj"],
            cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace")
        output = proc.stdout + proc.stderr
        (OUT.parent / f"mutant-{mid}.log").write_text(output, encoding="utf-8")
        failed = sorted(set(re.findall(r"^\s*Failed (\S+?)(?:\(.*?\))? \[", output, re.M)))
        summary = re.findall(r"(Passed!|Failed!)\s+-\s+Failed:\s+(\d+), Passed:\s+(\d+)", output)
        build_error = "error CS" in output or "Build FAILED" in output
        results[mid] = {"diff": diff, "exit": proc.returncode, "summary": summary,
                        "build_error": build_error, "failed": failed}
    finally:
        subprocess.run(["git", "checkout", "--", str(path)], cwd=ROOT)
        clean = subprocess.run(["git", "status", "--porcelain", "--untracked-files=no"], cwd=ROOT,
                               capture_output=True, text=True).stdout.strip()
        results[mid]["clean_after"] = clean == ""
    OUT.write_text(json.dumps(results, indent=2, ensure_ascii=False))
    print(mid, results[mid].get("summary"), len(results[mid].get("failed", [])), flush=True)
