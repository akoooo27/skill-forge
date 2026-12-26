CREATE TABLE pickups (
  id BIGINT PRIMARY KEY,
  driver_id BIGINT,
  status TEXT NOT NULL,
  updated_at TIMESTAMP NOT NULL
);
