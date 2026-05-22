-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 21, 2026 at 10:56 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `ewallet_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `transaksi`
--

CREATE TABLE `transaksi` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `jenis` enum('TOPUP','TRANSFER') NOT NULL,
  `nominal` bigint(20) NOT NULL DEFAULT 0,
  `pembayaran` varchar(50) DEFAULT NULL,
  `no_tujuan` varchar(20) DEFAULT NULL,
  `nama_penerima` varchar(100) DEFAULT NULL,
  `catatan` varchar(255) DEFAULT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'Berhasil',
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `transaksi`
--

INSERT INTO `transaksi` (`id`, `user_id`, `jenis`, `nominal`, `pembayaran`, `no_tujuan`, `nama_penerima`, `catatan`, `status`, `created_at`) VALUES
(1, 1, 'TOPUP', 100000, 'Indomaret', NULL, NULL, NULL, 'Berhasil', '2025-01-10 09:00:00'),
(2, 1, 'TOPUP', 50000, 'Alfamidi', NULL, NULL, NULL, 'Berhasil', '2025-01-12 14:30:00'),
(3, 1, 'TRANSFER', 25000, NULL, '08123456789', 'Budi', 'Bayar makan', 'Berhasil', '2025-01-13 11:15:00'),
(4, 1, 'TRANSFER', 10000, NULL, '082233445566', 'Siti', NULL, 'Berhasil', '2025-01-14 16:45:00'),
(5, 1, 'TOPUP', 200000, 'Indomaret', NULL, NULL, NULL, 'Berhasil', '2025-01-15 08:20:00');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `no_hp` varchar(20) NOT NULL,
  `saldo` bigint(20) NOT NULL DEFAULT 0,
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id`, `username`, `password`, `no_hp`, `saldo`, `created_at`) VALUES
(1, 'admin', '123', '08000000000', 25000, '2026-05-21 14:33:29'),
(2, 'Budi', 'budi123', '08123456789', 50000, '2026-05-21 14:33:29'),
(3, 'Siti', 'siti123', '082233445566', 50000, '2026-05-21 14:33:29'),
(4, 'Andi', 'andi123', '081299887766', 100000, '2026-05-21 14:33:29'),
(5, 'Dewi', 'dewi123', '085678901234', 75000, '2026-05-21 14:33:29');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `transaksi`
--
ALTER TABLE `transaksi`
  ADD PRIMARY KEY (`id`),
  ADD KEY `user_id` (`user_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD UNIQUE KEY `no_hp` (`no_hp`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `transaksi`
--
ALTER TABLE `transaksi`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `transaksi`
--
ALTER TABLE `transaksi`
  ADD CONSTRAINT `fk_transaksi_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
