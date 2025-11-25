/**
 * Utility functions for handling artwork images
 */

interface ImageMetadata {
  Order: number;
  IsPrimary: boolean;
  Type: string;
  StartByte: number;
  Length: number;
}

/**
 * Gets the primary image URL from artwork data
 * @param artwork - Artwork object
 * @returns Primary image URL or placeholder
 */
export const getArtworkImageUrl = (artwork: { artworkImage?: string; imageMetadata?: string }): string => {
  return formatArtworkImage(artwork.artworkImage, artwork.imageMetadata);
};

/**
 * Formats base64 image data with proper MIME type
 * @param artworkImage - Base64 image data from backend (already includes data: prefix)
 * @param imageMetadata - Optional metadata string containing image format info
 * @returns Formatted data URL or placeholder
 */
export const formatArtworkImage = (
  artworkImage?: string, 
  imageMetadata?: string,
  placeholder = '/uploads/placeholder.jpg'
): string => {
  if (!artworkImage || artworkImage === 'undefined' || artworkImage === 'null' || artworkImage.trim() === '') {
    return placeholder;
  }

  // Backend already sends data URL with proper format
  if (artworkImage.startsWith('data:')) {
    return artworkImage;
  }

  // Check if it's a regular URL (http/https)
  if (artworkImage.startsWith('http')) {
    return artworkImage;
  }

  // Fallback: format as base64 data URL if not properly formatted
  let mimeType = 'image/jpeg';
  if (imageMetadata) {
    try {
      const metadata: ImageMetadata[] = JSON.parse(imageMetadata);
      const primaryImage = metadata.find(img => img.IsPrimary) || metadata[0];
      
      if (primaryImage?.Type) {
        const typeMap: Record<string, string> = {
          'jpg': 'image/jpeg',
          'jpeg': 'image/jpeg',
          'png': 'image/png',
          'gif': 'image/gif',
          'webp': 'image/webp',
          'bmp': 'image/bmp'
        };
        
        mimeType = typeMap[primaryImage.Type.toLowerCase()] || 'image/jpeg';
      }
    } catch (error) {

    }
  }

  return `data:${mimeType};base64,${artworkImage}`;
};