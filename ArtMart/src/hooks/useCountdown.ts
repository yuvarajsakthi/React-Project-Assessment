import { useState, useEffect, useRef } from 'react';

interface CountdownTime {
  days: number;
  hours: number;
  minutes: number;
  seconds: number;
  isExpired: boolean;
}

export const useCountdown = (targetDate: string): CountdownTime => {
  const [timeLeft, setTimeLeft] = useState<CountdownTime>({
    days: 0,
    hours: 0,
    minutes: 0,
    seconds: 0,
    isExpired: false
  });
  
  const intervalRef = useRef<number | null>(null);
  const targetTimeRef = useRef<number>(0);

  useEffect(() => {
    const targetTime = new Date(targetDate).getTime();
    targetTimeRef.current = targetTime;
    
    // Clear existing interval
    if (intervalRef.current) {
      clearInterval(intervalRef.current);
    }

    const updateCountdown = () => {
      const now = Date.now();
      const distance = targetTimeRef.current - now;

      if (distance > 0) {
        const newTimeLeft = {
          days: Math.floor(distance / (1000 * 60 * 60 * 24)),
          hours: Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60)),
          minutes: Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60)),
          seconds: Math.floor((distance % (1000 * 60)) / 1000),
          isExpired: false
        };
        setTimeLeft(prev => {
          if (prev.seconds !== newTimeLeft.seconds || prev.minutes !== newTimeLeft.minutes) {
            return newTimeLeft;
          }
          return prev;
        });
      } else {
        setTimeLeft({
          days: 0,
          hours: 0,
          minutes: 0,
          seconds: 0,
          isExpired: true
        });
        if (intervalRef.current) {
          clearInterval(intervalRef.current);
          intervalRef.current = null;
        }
      }
    };

    // Initial update
    updateCountdown();
    
    // Set interval only if not expired
    if (targetTime > Date.now()) {
      intervalRef.current = setInterval(updateCountdown, 1000);
    }

    return () => {
      if (intervalRef.current) {
        clearInterval(intervalRef.current);
        intervalRef.current = null;
      }
    };
  }, [targetDate]);

  return timeLeft;
};

export default useCountdown;