## 2024-06-18 - [Allow closing image preview by clicking outside]
**Learning:** The Dialog_GalleryImagePreview currently requires hitting the "Close" button to dismiss the enlarged image. Enabling `closeOnClickedOutside = true;` makes navigating galleries much faster and feels significantly better for users previewing many generated images in succession. It aligns with standard modal image viewer behaviors.
**Action:** When implementing modal preview dialogs, especially for images, ensure `closeOnClickedOutside` is enabled so the user can easily dismiss the preview by clicking in the empty space.

## 2024-06-18 - [Allow closing image preview by clicking outside]
**Learning:** The Dialog_GalleryImagePreview currently requires hitting the "Close" button to dismiss the enlarged image. Enabling `closeOnClickedOutside = true;` makes navigating galleries much faster and feels significantly better for users previewing many generated images in succession. It aligns with standard modal image viewer behaviors.
**Action:** When implementing modal preview dialogs, especially for images, ensure `closeOnClickedOutside` is enabled so the user can easily dismiss the preview by clicking in the empty space.
