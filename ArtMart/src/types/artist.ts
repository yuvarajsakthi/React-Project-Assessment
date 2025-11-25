export interface Artist {
  artistId: string;
  name: string;
  bio?: string;
  birthYear?: string;
  deathYear?: string;
  nationality?: string;
  profileImage?: string;
  artworkCount?: number;
}

export interface ArtistWithArtworks extends Artist {
  artworks: ArtworkDto[];
  email?: string;
  phoneNumber?: string;
  galleryName?: string;
}

import type { ArtworkDto } from './artwork';