"""Pokreće 10 mutacija izvođenja ture nad testovima modula Exploration.

SAMO NAD PRIVREMENOM KOPIJOM, nikad nad radnim repozitorijumom: skripta menja izvorne fajlove
i vraća ih posle svake mutacije. Pisana je za komit 81de2600; ako se kod promeni, staje sa AssertionError.

Priprema (Git Bash, iz korena repozitorijuma):
  mkdir -p <kopija> && git archive HEAD backend | tar -x -C <kopija>
  docker run -d --rm --name mut-pg -e POSTGRES_PASSWORD=admin -p 127.0.0.1:55432:5432 postgres:17-alpine
  docker run -d --rm --name mut-neo -e NEO4J_AUTH=neo4j/explorer-dev -p 127.0.0.1:57687:7687 neo4j:5.26-community
Pokretanje:
  python mutacije.py <kopija>        sve mutacije, oko 15 minuta
  python mutacije.py <kopija> M2     samo jedna
Na kraju: docker stop mut-pg mut-neo

"Passed!" znači da je mutacija prošla neopaženo. K1 do K3 su kontrolne mutacije.
"""
import subprocess,os,re,sys
B=sys.argv[1].rstrip("/\\")+"/backend/"; ONLY=sys.argv[2] if len(sys.argv)>2 else ""; E=B+"Modules/Exploration/"
D=E+"Exploration.Domain/"; T=D+"TourExecutions/"
R=E+"Exploration.Infrastructure/Persistence/TourExecutions/TourExecutionRepository.cs"
X=T+"TourExecution.cs"; C=T+"ExecutionStatisticsCalculator.cs"
M=[
("M1 latest->oldest",R,"&& execution.TourId == tourId)\n            .OrderByDescending(execution => execution.StartedAt)","&& execution.TourId == tourId)\n            .OrderBy(execution => execution.StartedAt)"),
("M2 Resume ignores deadline",X,"if (!CanBeResumed(now, isLatestForTour))","if (Status != TourExecutionStatus.Abandoned || !isLatestForTour)"),
("M3 deadline from EndedAt",X,"now - LastActivityAt <= ResumeWindow","now - EndedAt <= ResumeWindow"),
("M4 percentage of abandoned",C,"100.0 * completedTourCount / finishedTourCount","100.0 * abandonedTourCount / finishedTourCount"),
("M5 last execution decides completed",C,"tourExecutions.Any(execution => execution.Status == TourExecutionStatus.Completed)","tourExecutions.MaxBy(execution => execution.StartedAt)!.Status == TourExecutionStatus.Completed"),
("M6 no tag Distinct",C,"tour.Tags.Distinct(StringComparer.OrdinalIgnoreCase)","tour.Tags"),
("M7 legacy duration zero",X,"return (EndedAt ?? now) - StartedAt;","return TimeSpan.Zero;"),
("K1 duration includes pause",X,"        return duration;\n","        return (EndedAt ?? now) - StartedAt;\n"),
("K2 distance joins segments",D+"RecordedPositions/PathDistanceCalculator.cs","if (path[i - 1].Segment == path[i].Segment)","if (path[i - 1].Segment <= path[i].Segment)"),
("K3 other active allowed",T+"TourResumer.cs","if (activeExecution is not null && activeExecution.Id != latestExecution.Id)","if (activeExecution is not null && activeExecution.Id == latestExecution.Id)"),
]
env=dict(os.environ,EXPLORER_TEST_DATABASE="Host=localhost;Port=55432;Database=mut;Username=postgres;Password=admin",Neo4j__Uri="bolt://localhost:57687")
P="Modules/Exploration/Exploration.Tests"
def run(a): 
    r=subprocess.run(a,cwd=B,env=env,capture_output=True,text=True,encoding="utf-8",errors="replace"); return r.returncode,r.stdout+r.stderr
for name,f,old,new in M:
    if ONLY and name.split()[0]!=ONLY: continue
    raw=open(f,"rb").read(); crlf=b"\r\n" in raw
    s=raw.decode("utf-8").replace("\r\n","\n")
    assert s.count(old)==1,(name,s.count(old))
    m=s.replace(old,new)
    try:
        open(f,"wb").write((m.replace("\n","\r\n") if crlf else m).encode("utf-8"))
        rc,o=run(["dotnet","build",P,"-v","q","--nologo"])
        print("=== "+name)
        if rc: print("BUILD FAILED\n"+o[-1500:]); continue
        rc,o=run(["dotnet","test",P,"--no-build","--nologo"])
        print("\n".join(l.strip() for l in o.splitlines() if re.search(r"\[FAIL\]|Failed! |Passed! ",l)))
    finally:
        open(f,"wb").write(raw)
    sys.stdout.flush()
