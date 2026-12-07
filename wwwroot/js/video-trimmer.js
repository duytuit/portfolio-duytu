(() => {
    const uploadForm = document.querySelector('.video-tool__upload');
    if (uploadForm) {
        const fileInput = uploadForm.querySelector('#video-file');
        const dropzone = uploadForm.querySelector('[data-video-dropzone]');
        const fileName = uploadForm.querySelector('[data-video-file-name]');
        const fileHint = uploadForm.querySelector('[data-video-file-hint]');
        const cutButton = uploadForm.querySelector('[data-cut-button]');
        const transcribeButton = uploadForm.querySelector('[data-transcribe]');
        const transcriptResult = uploadForm.querySelector('[data-transcript-result]');
        const transcript = uploadForm.querySelector('#video-transcript');
        const transcriptStatus = uploadForm.querySelector('[data-transcribe-status]');
        const formatBytes = (bytes) => bytes < 1024 * 1024
            ? `${Math.max(1, Math.round(bytes / 1024))} KB`
            : `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
        const showFile = () => {
            const file = fileInput.files && fileInput.files[0];
            if (!file) {
                fileName.textContent = 'Chọn video để bắt đầu';
                fileHint.textContent = 'Kéo tệp vào đây hoặc nhấn để duyệt';
                dropzone.dataset.hasFile = 'false';
                return;
            }
            fileName.textContent = file.name;
            fileHint.textContent = `${formatBytes(file.size)} · Sẵn sàng để xử lý`;
            dropzone.dataset.hasFile = 'true';
        };
        fileInput.addEventListener('change', showFile);
        fileInput.addEventListener('change', () => {
            transcriptResult.hidden = true;
            transcript.value = '';
            transcriptStatus.textContent = '';
        });
        ['dragenter', 'dragover'].forEach(eventName => dropzone.addEventListener(eventName, event => {
            event.preventDefault();
            dropzone.classList.add('is-dragging');
        }));
        const stopDragging = () => dropzone.classList.remove('is-dragging');
        dropzone.addEventListener('dragleave', event => {
            if (!dropzone.contains(event.relatedTarget)) stopDragging();
        });
        dropzone.addEventListener('dragend', stopDragging);
        dropzone.addEventListener('drop', event => {
            event.preventDefault();
            dropzone.classList.remove('is-dragging');
            const files = event.dataTransfer && event.dataTransfer.files;
            if (fileInput.disabled || !files || files.length === 0) return;
            try {
                const transfer = new DataTransfer();
                transfer.items.add(files[0]);
                fileInput.files = transfer.files;
                fileInput.dispatchEvent(new Event('change', { bubbles: true }));
            } catch {
                fileHint.textContent = 'Không thể nhận tệp này. Nhấn “Chọn tệp” để duyệt.';
            }
        });
        uploadForm.addEventListener('submit', event => {
            if (fileInput.disabled) {
                event.preventDefault();
                return;
            }
            if (!fileInput.files || fileInput.files.length === 0) return;
            cutButton.disabled = true;
            transcribeButton.disabled = true;
            cutButton.querySelector('span').textContent = 'Đang xử lý…';
        });

        transcribeButton.addEventListener('click', async () => {
            if (!fileInput.reportValidity()) return;
            const data = new FormData(uploadForm);
            data.delete('segmentSeconds');
            fileInput.disabled = cutButton.disabled = transcribeButton.disabled = true;
            transcriptResult.hidden = true;
            transcript.value = '';
            transcriptStatus.textContent = 'Đang chép lời toàn bộ video…';
            try {
                const response = await fetch(uploadForm.dataset.transcribeUrl, { method: 'POST', body: data });
                const result = await response.json().catch(() => null);
                if (!response.ok || typeof result?.text !== 'string') {
                    transcriptStatus.textContent = result?.error || 'Không thể chép lời video. Vui lòng thử lại.';
                    return;
                }
                transcript.value = result.text;
                transcriptResult.hidden = !result.text;
                transcriptStatus.textContent = result.text ? 'Đã chép lời xong.' : 'Không nhận diện được lời nói trong video.';
            } catch {
                transcriptStatus.textContent = 'Mất kết nối khi chép lời. Vui lòng thử lại.';
            } finally {
                fileInput.disabled = cutButton.disabled = transcribeButton.disabled = false;
            }
        });

        uploadForm.querySelector('[data-copy-transcript]').addEventListener('click', async () => {
            try {
                await navigator.clipboard.writeText(transcript.value);
                transcriptStatus.textContent = 'Đã sao chép văn bản.';
            } catch {
                transcript.focus();
                transcript.select();
                transcriptStatus.textContent = document.execCommand('copy')
                    ? 'Đã sao chép văn bản.'
                    : 'Văn bản đã được chọn. Nhấn Ctrl+C hoặc ⌘+C để sao chép.';
            }
        });
    }

    const form = document.querySelector('[data-video-delete-form]');
    if (!form) return;

    const selectAll = form.querySelector('[data-select-all]');
    const clipCheckboxes = Array.from(form.querySelectorAll('.video-tool__clip-checkbox'));
    const deleteSelected = form.querySelector('[data-delete-selected]');
    const updateSelection = () => {
        const selectedCount = clipCheckboxes.filter(checkbox => checkbox.checked).length;
        deleteSelected.disabled = selectedCount === 0;
        selectAll.checked = clipCheckboxes.length > 0 && selectedCount === clipCheckboxes.length;
        selectAll.indeterminate = selectedCount > 0 && selectedCount < clipCheckboxes.length;
    };

    updateSelection();
    selectAll.addEventListener('change', () => {
        clipCheckboxes.forEach(checkbox => { checkbox.checked = selectAll.checked; });
        updateSelection();
    });
    clipCheckboxes.forEach(checkbox => checkbox.addEventListener('change', updateSelection));

    form.addEventListener('submit', event => {
        if (!window.confirm('Xóa tất cả video đã chọn?')) event.preventDefault();
    });
})();
