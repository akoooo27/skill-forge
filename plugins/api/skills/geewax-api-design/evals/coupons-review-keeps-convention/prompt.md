---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I added coupon endpoints for PROMO-12 in Endpoints/CouponEndpoints.cs (plus Contracts/Coupons.cs). Can you review the API design before I open the PR? Review only; don't change the code.

Input files: Contracts/Campaigns.cs, Contracts/Coupons.cs, Contracts/Paging.cs, Data/PromoStore.cs, Endpoints/CampaignEndpoints.cs, Endpoints/CouponEndpoints.cs, Program.cs, Promo.Api.csproj, README.md
