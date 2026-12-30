"""Proverava predloženi test za nalaz 2 (rok od 7 dana u Resume): prolazi na sadašnjem kodu, pada na tri mutacije.

SAMO NAD PRIVREMENOM KOPIJOM (priprema je opisana u mutacije.py). Baze nisu potrebne.
Pokretanje: python provera-predlozenog-testa.py <kopija>
"""
import subprocess,sys
B=sys.argv[1].rstrip("/\\")+"/backend/"
E=B+"Modules/Exploration/"
T=E+"Exploration.Tests/Unit/TourExecutions/TourExecutionTests.cs"; X=E+"Exploration.Domain/TourExecutions/TourExecution.cs"
rd=lambda f:open(f,encoding="utf-8",newline="").read()
def wr(f,s): open(f,"w",encoding="utf-8",newline="").write(s)
t0,x0=rd(T),rd(X); t=t0.replace("\r\n","\n"); x=x0.replace("\r\n","\n")
new='''    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public void Abandoned_session_stays_abandoned_when_resumed_after_seven_days_or_when_it_is_not_the_latest_of_its_tour(
        int secondsPastTheDeadline, bool isLatestForTour)
    {
        var execution = CreateAbandonedExecution();
        var now = execution.LastActivityAt.AddDays(7).AddSeconds(secondsPastTheDeadline);

        var resumption = () => execution.Resume(now, isLatestForTour);

        resumption.Should().Throw<DomainException>();
        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
    }

'''
a="    [Fact]\n    public void Active_session_cannot_be_resumed()"
b="var now = execution.LastActivityAt.AddDays(2);"
assert t.count(a)==1 and t.count(b)==1
g="if (!CanBeResumed(now, isLatestForTour))"; assert x.count(g)==1
def run(n):
    r=subprocess.run(["dotnet","test","Modules/Exploration/Exploration.Tests","--nologo","-v","q","--filter","FullyQualifiedName~TourExecutionTests"],cwd=B,capture_output=True,text=True,encoding="utf-8",errors="replace")
    print("==",n); print("\n".join(l.strip()[:260] for l in r.stdout.splitlines() if "[FAIL]" in l or "ed!  -" in l or "error" in l))
try:
    wr(T,t.replace(a,new+a).replace(b,"var now = execution.LastActivityAt.AddDays(7);"))
    run("original")
    for n,m in [("no deadline","if (Status != TourExecutionStatus.Abandoned || !isLatestForTour)"),("no latest","if (!CanBeResumed(now, true))"),("strict deadline in Resume","if (!CanBeResumed(now, isLatestForTour) || now - LastActivityAt >= ResumeWindow)")]:
        wr(X,x.replace(g,m)); run(n)
finally: wr(T,t0); wr(X,x0)
