import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { type Artist, type ArtistWithArtworks } from '../types/artist';
import api from '../api/axiosConfig';

interface ArtistState {
  artists: Artist[];
  currentArtist: ArtistWithArtworks | null;
  loading: boolean;
  error: string | null;
  lastFetch: number;
  fetchArtists: (force?: boolean) => Promise<void>;
  fetchArtistWithArtworks: (artistId: string) => Promise<void>;
  clearError: () => void;
}

const CACHE_DURATION = 5 * 60 * 1000; // 5 minutes

export const useArtistStore = create<ArtistState>()(devtools((set, get) => ({
  artists: [],
  currentArtist: null,
  loading: false,
  error: null,
  lastFetch: 0,

  fetchArtists: async (force = false) => {
    const { lastFetch, artists } = get();
    const now = Date.now();
    
    if (!force && lastFetch && now - lastFetch < CACHE_DURATION && artists.length > 0) {
      return;
    }
    
    set({ loading: true, error: null });
    try {
      const response = await api.get('/Artist');
      const data = response.data;
      
      if (data.success && data.data) {
        const artists = data.data.map((user: any) => {
          let profileImage = `/uploads/placeholder.jpg`;
          if (user.profileImage) {
            if (user.profileImage.startsWith('data:') || user.profileImage.startsWith('http')) {
              profileImage = user.profileImage;
            } else {
              profileImage = `data:image/jpeg;base64,${user.profileImage}`;
            }
          }
          
          return {
            artistId: user.userId,
            name: `${user.firstName} ${user.lastName}`,
            profileImage,
            birthYear: user.birthYear || '',
            nationality: user.nationality || ''
          };
        });
        set({ loading: false, artists, lastFetch: now });
      } else {
        set({ loading: false, artists: [], lastFetch: now });
      }
    } catch (error: any) {
      set({ loading: false, error: error.message || 'Failed to fetch artists' });
    }
  },

  fetchArtistWithArtworks: async (artistId) => {
    const { currentArtist, lastFetch } = get();
    const now = Date.now();
    
    if (currentArtist?.artistId === artistId && lastFetch && now - lastFetch < CACHE_DURATION) {
      return;
    }
    
    set({ loading: true, error: null });
    try {
      const [artistResponse, artworksResponse] = await Promise.all([
        api.post(`/Artist/details`, { id: artistId }),
        api.post(`/artworks/artist`, { id: artistId }).catch(() => ({ data: { success: false, data: [] } }))
      ]);
      
      const artistData = artistResponse.data;
      const artworksData = artworksResponse.data;
      
      if (!artistData.success) {
        throw new Error('Failed to load artist data');
      }
      
      const artist = artistData.data;
      const artworks = artworksData.success ? artworksData.data || [] : [];
      
      let profileImage = `/uploads/placeholder.jpg`;
      if (artist.profileImage) {
        if (artist.profileImage.startsWith('data:') || artist.profileImage.startsWith('http')) {
          profileImage = artist.profileImage;
        } else {
          profileImage = `data:image/jpeg;base64,${artist.profileImage}`;
        }
      }
      
      const artistWithArtworks = {
        artistId,
        name: `${artist.firstName} ${artist.lastName}`,
        profileImage,
        email: artist.email,
        phoneNumber: artist.phoneNumber,
        galleryName: artist.galleryName,
        artworks
      };
      
      set({ loading: false, currentArtist: artistWithArtworks, lastFetch: now });
    } catch (error: any) {
      set({ loading: false, error: error.message || 'Failed to fetch artist' });
    }
  },

  clearError: () => set({ error: null })
}), { name: 'ArtistStore' }));