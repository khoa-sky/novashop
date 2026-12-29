# 05. HƯỚNG DẪN TÍCH HỢP AI TỪ GITHUB / OLLAMA LOCAL CHO NOVA.VN

Tài liệu hướng dẫn cấu hình tầng AI đa nguồn (**Pluggable AI Provider**) trong `Services/AIChatService.cs` cho chatbot **NOVA.VN AI Stylist** (ASP.NET Web Forms `.NET Framework 4.7.2`).

---

## 1. Kiến trúc & Nguyên tắc An toàn

- **Tương thích đa nguồn (OpenAI-Compatible):**
  - `ollama`: Kết nối trực tiếp tới **Ollama** (`https://github.com/ollama/ollama` — giấy phép MIT) qua chuẩn `http://localhost:11434/v1/chat/completions`, miễn phí 100%, không cần thẻ tín dụng hay API key trả phí.
  - `custom`: Kết nối tới bất kỳ dịch vụ AI mã nguồn mở / miễn phí nào có giao thức tương thích OpenAI Chat Completions (`Groq`, `Google AI Studio / Gemini OpenAI-compatible`, `OpenRouter`, `llama.cpp`, `vLLM`, `LocalAI`, `LM Studio`, `AnythingLLM`, `Dify`, `Flowise`).
  - `openai`: Kết nối tới OpenAI Responses API chính thức (`https://api.openai.com/v1/responses`).
  - `local` (hoặc khi chưa cấu hình / dịch vụ tắt): Tự động fallback mượt về `Services/StylistAdvisor.cs` không gây lỗi `500`.
- **Không bịa dữ liệu (100% Grounded):** Sản phẩm, giá bán, biến thể màu/size, tồn kho, tổng tiền combo, giỏ hàng và đơn hàng luôn truy xuất từ `NovaShopDB` (EF6). Câu trả lời từ LLM được hậu kiểm để loại bỏ URL tự sinh, thẻ suy luận `<think>...</think>` và mọi con số giá lệch khỏi dữ liệu kho.
- **Bảo mật & Chống SSRF:** Không lưu key trong `Web.config`; `NOVA_AI_BASE_URL` chỉ chấp nhận `http://localhost`, `http://127.0.0.1` hoặc `https://` hợp lệ (tắt redirect, chặn IP nội bộ/metadata).

---

## 2. Chế độ Mặc định: Chạy AI Miễn phí bằng Ollama (`ollama/ollama`)

### Bước 1 — Cài đặt Ollama & Tải model tiếng Việt tốt
1. Tải bản cài Windows chính thức từ GitHub/trang chủ Ollama: `https://github.com/ollama/ollama` (hoặc dùng `winget install Ollama.Ollama`).
2. Mở PowerShell kéo một model nhẹ, hỗ trợ tiếng Việt mượt (gợi ý `qwen2.5:7b` cho máy 16GB RAM hoặc `qwen2.5:3b` cho máy 8GB RAM):

```powershell
ollama pull qwen2.5:7b
ollama serve
```
*(Trên Windows, ứng dụng Ollama chạy nền sẵn ở `http://localhost:11434`).*

### Bước 2 — Đặt biến môi trường cho NOVA.VN (1 lần duy nhất)

```powershell
[Environment]::SetEnvironmentVariable("NOVA_AI_PROVIDER", "ollama", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_BASE_URL", "http://localhost:11434/v1/chat/completions", "User")
[Environment]::SetEnvironmentVariable("NOVA_CHAT_MODEL", "qwen2.5:7b", "User")
```

> Sau khi đặt biến môi trường, **khởi động lại Visual Studio / IIS Express** để tiến trình web nhận cấu hình mới.

---

## 3. Chuyển đổi sang các nguồn AI khác (GitHub Models / Repo tự host / OpenAI)

### A. Dùng Groq Cloud hoặc Google Gemini (Miễn phí, không cần tải model nặng)

**Groq Cloud** (tạo key miễn phí tại `https://console.groq.com/keys`):
```powershell
[Environment]::SetEnvironmentVariable("NOVA_AI_PROVIDER", "custom", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_BASE_URL", "https://api.groq.com/openai/v1/chat/completions", "User")
[Environment]::SetEnvironmentVariable("NOVA_CHAT_MODEL", "llama-3.3-70b-versatile", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_API_KEY", "gsk_...", "User")
```

**Google AI Studio / Gemini** (tạo key miễn phí tại `https://aistudio.google.com/apikey`):
```powershell
[Environment]::SetEnvironmentVariable("NOVA_AI_PROVIDER", "custom", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_BASE_URL", "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions", "User")
[Environment]::SetEnvironmentVariable("NOVA_CHAT_MODEL", "gemini-3.5-flash-lite", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_API_KEY", "AIza...", "User")
```

### B. Dùng repo local khác (`llama.cpp`, `LM Studio`, `vLLM`, `LocalAI`)
```powershell
[Environment]::SetEnvironmentVariable("NOVA_AI_PROVIDER", "custom", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_BASE_URL", "http://127.0.0.1:1234/v1/chat/completions", "User")
[Environment]::SetEnvironmentVariable("NOVA_CHAT_MODEL", "qwen2.5-7b-instruct", "User")
```

### C. Dùng OpenAI API chính thức
```powershell
[Environment]::SetEnvironmentVariable("NOVA_AI_PROVIDER", "openai", "User")
[Environment]::SetEnvironmentVariable("NOVA_AI_BASE_URL", $null, "User")
[Environment]::SetEnvironmentVariable("NOVA_CHAT_MODEL", "gpt-4.1-mini", "User")
[Environment]::SetEnvironmentVariable("OPENAI_API_KEY", "sk-proj-...", "User")
```

### D. Tắt AI ngoài (chỉ dùng `StylistAdvisor` cục bộ siêu tốc)
```powershell
[Environment]::SetEnvironmentVariable("NOVA_AI_PROVIDER", "local", "User")
```

---

## 4. Kiểm tra nhanh cấu hình & Tinh chỉnh tính cách Stylist

- Chạy script kiểm tra kết nối provider và chatbot:
  ```powershell
  powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\test-ai-provider.ps1
  ```
- Chỉnh sửa tính cách, quy tắc phối đồ hoặc bảng size trực tiếp tại `App_Data/Prompts/nova_stylist_system_prompt.md` — hệ thống tự động nạp lại nhờ `CacheDependency` mà không cần build lại project.
