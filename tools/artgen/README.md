# Artgen LLM 像素工作流

本目录提供给 Codex / Reasonix 调用的像素资产 harness。
它不调用图像生成模型，也不需要本地 Stable Diffusion。
新的工作流是：让通用语言模型输出严格 JSON 像素矩阵，再由本地脚本校验、渲染 PNG、生成 contact sheet。

## 1. 工作流

```text
manifest 资产规格
  -> make_llm_prompt.js 生成模型提示
  -> 通用 LLM 输出 JSON 像素矩阵
  -> validate_pixel_json.js 校验尺寸和色板
  -> render_pixel_json.js 渲染 PNG
  -> contact_sheet.html 人工筛选
```

输出只进入 `Assets/Source/Concepts/llm-pixels/`，不会覆盖 `Content/` 下的正式贴图。

## 2. 文件说明

| 文件 | 用途 |
|------|------|
| `manifests/tang_relic_llm_pixels.json` | 唐朝遗迹 tileset 的资产规格、色板和设计描述 |
| `make_llm_prompt.js` | 从 manifest 生成可发给 LLM 的严格 JSON 任务提示 |
| `validate_pixel_json.js` | 校验 LLM 输出的 JSON 像素矩阵 |
| `render_pixel_json.js` | 将 JSON 像素矩阵渲染为 PNG 并生成报告/contact sheet |
| `samples/tang_relic_llm_pixels.sample.json` | 本地样例输入，用于烟测 |
| `make_contact_sheet.js` | 从已有 PNG 目录重新生成 contact sheet |
| `quantize_palette.js` | 对已有 PNG 进行色板量化，作为备选后处理 |

## 3. 生成 LLM 提示

生成全部资产的 prompt：

```powershell
node tools/artgen/make_llm_prompt.js `
  --manifest tools/artgen/manifests/tang_relic_llm_pixels.json `
  --variants 4 `
  --out Assets/Source/Concepts/llm-pixels/prompts/tang-relic-all.json
```

只生成部分资产的 prompt：

```powershell
node tools/artgen/make_llm_prompt.js `
  --assets TangBrick,CrackedTangBrick,GoldVeinBrick `
  --variants 8 `
  --out Assets/Source/Concepts/llm-pixels/prompts/tang-bricks.json
```

把输出文件内容交给 MiniMax-M2.5 或其他通用语言模型。
模型必须返回纯 JSON，不要 markdown 代码块。

## 4. 校验和渲染

假设模型输出保存为：

```text
Assets/Source/Concepts/llm-pixels/raw/tang-bricks-output.json
```

先校验：

```powershell
node tools/artgen/validate_pixel_json.js `
  --input Assets/Source/Concepts/llm-pixels/raw/tang-bricks-output.json
```

再渲染：

```powershell
node tools/artgen/render_pixel_json.js `
  --input Assets/Source/Concepts/llm-pixels/raw/tang-bricks-output.json `
  --run-id tang-bricks-001
```

输出目录：

```text
Assets/Source/Concepts/llm-pixels/tang-relic-tileset/tang-bricks-001/
```

每次运行会生成：

- `run.json`
- `report.md`
- `contact_sheet.html`
- 每个资产候选 PNG

## 5. 本地烟测

```powershell
node tools/artgen/validate_pixel_json.js `
  --input tools/artgen/samples/tang_relic_llm_pixels.sample.json

node tools/artgen/render_pixel_json.js `
  --input tools/artgen/samples/tang_relic_llm_pixels.sample.json `
  --run-id sample-smoke
```

烟测输出可以删除，不影响工具。

## 6. Reasonix 调用边界

给 Reasonix 的任务应限定为：

1. 调用 `make_llm_prompt.js` 生成 prompt 文件。
2. 调用通用 LLM，把 prompt 文件作为输入，要求返回严格 JSON。
3. 将 LLM 输出保存到 `Assets/Source/Concepts/llm-pixels/raw/`。
4. 调用 `validate_pixel_json.js` 校验。
5. 校验通过后调用 `render_pixel_json.js` 渲染。
6. 打开或报告 `contact_sheet.html`。
7. 不覆盖 `Content/` 下任何 PNG。

