\set ON_ERROR_STOP on
SET search_path=payment;
CREATE FUNCTION pg_temp.u(k text) RETURNS uuid LANGUAGE sql IMMUTABLE AS $$ select md5(k)::uuid $$;
INSERT INTO "Products"("Id","EntityId","Name","OwnerId","Price","IsInOffer","FirstOfferedOn","GroupPriceScale")
SELECT pg_temp.u('prod'||i),pg_temp.u('ent'||i),'Tura '||substr(md5(i::text),1,12),pg_temp.u('user'||((i-1)%500+1)),100,i%20<>0,current_date-100,
 CASE WHEN i%5=0 THEN '{"Tiers":[{"MinParticipants":3,"Percentage":10},{"MinParticipants":5,"Percentage":20}]}'::jsonb END
FROM generate_series(1,10000) i;
INSERT INTO "Discounts"("Id","OwnerId","Percentage","IsEndedEarly","ProductIds","Period_Start","Period_End")
SELECT pg_temp.u('disc'||d),pg_temp.u('user'||d),10+d%40,false,
 ARRAY(SELECT pg_temp.u('prod'||((d-1)*5+k)) FROM generate_series(1,5) k),
 CASE WHEN d<=300 THEN current_date-2 WHEN d<=800 THEN current_date-60 ELSE current_date+10 END,
 CASE WHEN d<=300 THEN current_date+7 WHEN d<=800 THEN current_date-40 ELSE current_date+20 END
FROM generate_series(1,1000) d;
INSERT INTO "Wallets"("Id","UserId") SELECT pg_temp.u('wal'||i),pg_temp.u('user'||i) FROM generate_series(1,50000) i;
CREATE TEMP TABLE w(u int primary key,t int,p int,s int);
INSERT INTO w SELECT i,5,4,CASE WHEN i<=500 THEN 10 ELSE 0 END FROM generate_series(1,50000) i;
UPDATE w SET t=v.t,p=v.p,s=v.s FROM (VALUES (1,0,0,5000),(2,5,5,5000),(3,10,10,5000),(1002,20,20,0),(1003,50,50,0),(1004,50,50,50),(1005,100,100,0),
 (3011,20,20,20),(3012,20,20,20),(3013,20,20,20),(3014,20,20,20),(3015,20,20,20)) v(u,t,p,s) WHERE w.u=v.u;
INSERT INTO "Transactions"("Id","WalletId","Type","Amount","CreatedAt","IsCancelled") SELECT gen_random_uuid(),pg_temp.u('wal'||u),1,1000,now()-g*interval '1 day',false FROM w,generate_series(1,t) g;
INSERT INTO "Payments"("Id","WalletId","EntityId","Name","OwnerId","Price","PaidAt") SELECT gen_random_uuid(),pg_temp.u('wal'||u),pg_temp.u('ent'||(5000+g)),'Tura '||g,pg_temp.u('user'||g),10,now()-g*interval '1 day' FROM w,generate_series(1,p) g;
INSERT INTO "SaleIncomes"("Id","WalletId","Amount","ReceivedAt","ProductNames") SELECT gen_random_uuid(),pg_temp.u('wal'||u),100,now()-g*interval '1 hour',ARRAY['Tura '||g] FROM w,generate_series(1,s) g;
-- 50,000 carts, 3 items; product 6 (discount 2) in 5,000 carts, product 11 (discount 3) in 25,000
INSERT INTO "Carts"("Id","UserId","Items")
SELECT pg_temp.u('cart'||c),pg_temp.u('user'||c),(SELECT jsonb_agg(jsonb_build_object('EntityId',pg_temp.u('ent'||x),'Name','Tura '||x,'Price',100,'PriceWhenAdded',100)) FROM unnest(ARRAY[
 CASE WHEN c BETWEEN 2001 AND 2004 THEN 9000+c-2000 ELSE c%4000+1001 END, c%2000+5001,
 CASE WHEN c BETWEEN 4001 AND 9000 THEN 6 WHEN c BETWEEN 10001 AND 35000 THEN 11 ELSE c%900+100 END]) x)
FROM generate_series(1,50000) c;
-- single-item carts for the purchase scenarios
UPDATE "Carts" SET "Items"=jsonb_build_array("Items"->0) WHERE "UserId" IN (SELECT pg_temp.u('user'||c) FROM generate_series(2001,2004) c);
-- a few carts with products 1..5 (discount 1)
UPDATE "Carts" SET "Items"="Items"||jsonb_build_array(jsonb_build_object('EntityId',pg_temp.u('ent1'),'Name','Tura 1','Price',100,'PriceWhenAdded',100)) WHERE "UserId" IN (SELECT pg_temp.u('user'||c) FROM generate_series(40001,40050) c);
INSERT INTO "PurchaseTokens"("Id","UserId","EntityId","Name","PurchasedAt","CouponDiscount","OwnerId","PriceAfterCoupon","RegularPrice")
SELECT gen_random_uuid(),pg_temp.u('user'||(10000+n%40000)),pg_temp.u('ent'||p),'Tura '||p,now()-n*interval '1 minute',0,pg_temp.u('user'||((p-1)%500+1)),100,100
FROM (SELECT n,CASE WHEN n<=5000 THEN (n%20)*500+1 ELSE 2+(n%499)+(n%20)*500 END p FROM generate_series(1,200000) n) q;
INSERT INTO "GroupPurchases"("Id","OrganizerId","ProductId","Deadline","IsCompleted")
SELECT pg_temp.u('gp'||g),pg_temp.u('user'||CASE g WHEN 1 THEN 3001 WHEN 2 THEN 3011 WHEN 3 THEN 3021 ELSE 20000+g*5 END),pg_temp.u('prod'||CASE g WHEN 1 THEN 9004 WHEN 2 THEN 9004 WHEN 3 THEN 9003 ELSE 9000+g%500 END),now()+interval '5 days',false FROM generate_series(1,2000) g;
INSERT INTO "GroupPurchaseParticipants"("Id","GroupPurchaseId","UserId","Share_Amount")
SELECT gen_random_uuid(),pg_temp.u('gp'||g),pg_temp.u('user'||(k+CASE g WHEN 1 THEN 3001 WHEN 2 THEN 3011 WHEN 3 THEN 3021 ELSE 20000+g*5 END)),100 FROM generate_series(1,2000) g,generate_series(0,4) k;
VACUUM ANALYZE;
