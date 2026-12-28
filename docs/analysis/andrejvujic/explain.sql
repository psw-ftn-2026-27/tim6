-- Upiti za ponavljanje EXPLAIN provere iz merenja.md.
-- Samo citanje; plan i vreme zavise od podataka u bazi.
-- UUID je ID demo naloga explorer1@explorer.dev.

-- Citanje dospelih poslova na svakih pet sekundi.
EXPLAIN (ANALYZE, BUFFERS)
SELECT s."Id"
FROM shared."ScheduledJobs" s
WHERE s."Status" = 'Scheduled' AND s."ScheduledFor" <= now()
ORDER BY s."ScheduledFor";

-- Zavrseni izazovi jednog igraca: tri vrste izazova u jednom upitu.
EXPLAIN (ANALYZE, BUFFERS)
SELECT result."TouristId", result."ChallengeId", result."Name",
       result."Kind", result."EarnedXp", result."SolvedAt"
FROM (
    SELECT p."TouristId", q."Id" AS "ChallengeId", q."Name",
           0 AS "Kind", p."EarnedXp", p."SolvedAt"
    FROM games."ChallengeProgresses" p
    JOIN games."Quizzes" q ON p."ChallengeId" = q."Id"
    WHERE p."TouristId" = ANY (ARRAY['20000000-0000-0000-0000-000000000001'::uuid])
      AND p."SolvedAt" IS NOT NULL
    UNION ALL
    SELECT p."TouristId", s."Id" AS "ChallengeId", s."Name",
           1 AS "Kind", p."EarnedXp", p."SolvedAt"
    FROM games."ChallengeProgresses" p
    JOIN games."SocialChallenges" s ON p."ChallengeId" = s."Id"
    WHERE p."TouristId" = ANY (ARRAY['20000000-0000-0000-0000-000000000001'::uuid])
      AND p."SolvedAt" IS NOT NULL
    UNION ALL
    SELECT p."TouristId", l."Id" AS "ChallengeId", l."Name",
           2 AS "Kind", p."EarnedXp", p."SolvedAt"
    FROM games."ChallengeProgresses" p
    JOIN games."LocationChallenges" l ON p."ChallengeId" = l."Id"
    WHERE p."TouristId" = ANY (ARRAY['20000000-0000-0000-0000-000000000001'::uuid])
      AND p."SolvedAt" IS NOT NULL
) result
ORDER BY result."SolvedAt" DESC;

-- Tri upita koja zajedno grade pregled prodaje jednog autora.
EXPLAIN (ANALYZE, BUFFERS)
SELECT sales."EntityId", product."Name", sales."SaleCount", sales."Earnings"
FROM (
    SELECT token."EntityId", count(*)::int AS "SaleCount",
           COALESCE(sum(token."PriceAfterCoupon"), 0)::int AS "Earnings"
    FROM payment."PurchaseTokens" token
    WHERE token."OwnerId" = '20000000-0000-0000-0000-000000000001'::uuid
    GROUP BY token."EntityId"
) sales
JOIN payment."Products" product ON sales."EntityId" = product."EntityId"
ORDER BY sales."SaleCount" DESC, product."Name", sales."EntityId";

EXPLAIN (ANALYZE, BUFFERS)
SELECT count(*)::int
FROM (
    SELECT DISTINCT token."UserId"
    FROM payment."PurchaseTokens" token
    WHERE token."OwnerId" = '20000000-0000-0000-0000-000000000001'::uuid
) buyers;

EXPLAIN (ANALYZE, BUFFERS)
SELECT product."Id", product."EntityId", product."Name", product."Price"
FROM payment."Products" product
WHERE product."OwnerId" = '20000000-0000-0000-0000-000000000001'::uuid
  AND product."IsInOffer"
  AND NOT EXISTS (
      SELECT 1
      FROM payment."PurchaseTokens" token
      WHERE token."OwnerId" = '20000000-0000-0000-0000-000000000001'::uuid
        AND token."EntityId" = product."EntityId")
ORDER BY product."Name", product."Id";

-- Skupi delovi administratorskog zahteva za uspesne poslove.
EXPLAIN (ANALYZE, BUFFERS)
SELECT count(*)::int
FROM shared."ScheduledJobs" s
WHERE s."Status" = 'Succeeded'
  AND EXISTS (
      SELECT 1
      FROM ROWS FROM (jsonb_to_recordset(s."Attempts") AS
          ("AttemptedAt" timestamp with time zone)) WITH ORDINALITY AS a
      WHERE a."AttemptedAt" >= now() - interval '30 days');

EXPLAIN (ANALYZE, BUFFERS)
SELECT s."Id", s."JobName", s."EntityId", s."ScheduledFor", s."Status", s."Attempts"
FROM shared."ScheduledJobs" s
WHERE s."Status" = 'Succeeded'
  AND EXISTS (
      SELECT 1
      FROM ROWS FROM (jsonb_to_recordset(s."Attempts") AS
          ("AttemptedAt" timestamp with time zone)) WITH ORDINALITY AS a
      WHERE a."AttemptedAt" >= now() - interval '30 days')
ORDER BY s."ScheduledFor", s."Id"
LIMIT 20 OFFSET 0;
