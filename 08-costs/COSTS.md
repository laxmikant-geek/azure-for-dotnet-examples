# Part 8 — hobby-scale cost worksheet

See the article for the full discussion. Quick reference (approx USD/month, 2026):

| Item | SKU | Approx cost |
|---|---|---|
| App Service | B1 Linux | ~$13 |
| Azure SQL | Serverless, auto-pause | ~$5–15 |
| Storage | LRS, few GB | < $1 |
| Bandwidth | first 100 GB | $0 |
| **Azure total** | | **~$19–30** |
| VPS alternative | DigitalOcean 2 GB droplet | $12 flat |

Set a budget alert before anything else:
```bash
az consumption budget create --budget-name hobby-cap --amount 30 \
  --time-grain Monthly --category Cost
```
