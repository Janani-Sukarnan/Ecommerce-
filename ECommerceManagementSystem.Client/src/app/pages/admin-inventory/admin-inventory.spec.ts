import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';

import { AdminInventory } from './admin-inventory';
import { InventoryService } from '../../services/inventory';

describe('AdminInventory', () => {
  let fixture: ComponentFixture<AdminInventory>;
  let component: AdminInventory;

  let inventoryService: {
    getInventory: ReturnType<typeof vi.fn>;
    getLowStock: ReturnType<typeof vi.fn>;
    getOutOfStock: ReturnType<typeof vi.fn>;
    adjustStock: ReturnType<typeof vi.fn>;
  };

  const mockInventory = [
    {
      inventoryId: 1,
      productId: 7,
      productName: 'Customer Access Test',
      sku: 'CAT-007',
      availableStock: 8,
      reorderLevel: 10,
      isLowStock: true,
      isOutOfStock: false,
      lastUpdated: '2026-12-11T10:00:00'
    },
    {
      inventoryId: 2,
      productId: 8,
      productName: 'Wireless Mouse',
      sku: 'WM-008',
      availableStock: 0,
      reorderLevel: 5,
      isLowStock: false,
      isOutOfStock: true,
      lastUpdated: '2026-12-11T11:00:00'
    },
    {
      inventoryId: 3,
      productId: 9,
      productName: 'Keyboard',
      sku: 'KB-009',
      availableStock: 25,
      reorderLevel: 10,
      isLowStock: false,
      isOutOfStock: false,
      lastUpdated: '2026-12-11T12:00:00'
    }
  ];

  beforeEach(() => {
    inventoryService = {
      getInventory: vi.fn().mockReturnValue(of(mockInventory)),
      getLowStock: vi.fn().mockReturnValue(of([mockInventory[0]])),
      getOutOfStock: vi.fn().mockReturnValue(of([mockInventory[1]])),
      adjustStock: vi.fn()
    };

    TestBed.configureTestingModule({
      imports: [AdminInventory],
      providers: [
        {
          provide: InventoryService,
          useValue: inventoryService
        }
      ]
    });

    fixture = TestBed.createComponent(AdminInventory);
    component = fixture.componentInstance;
  });

  it('should create the inventory component', () => {
    expect(component).toBeTruthy();
  });

  it('should load inventory when initialized', () => {
    fixture.detectChanges();

    expect(inventoryService.getInventory).toHaveBeenCalledOnce();
    expect(component.inventory).toEqual(mockInventory);
    expect(component.loading).toBe(false);
  });

  it('should display an inventory loading error', () => {
    inventoryService.getInventory.mockReturnValue(
      throwError(() => new Error('Server error'))
    );

    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => {});

    fixture.detectChanges();

    expect(component.loading).toBe(false);
    expect(component.errorMessage).toBe(
      'Unable to load inventory. Please try again.'
    );

    consoleError.mockRestore();
  });

  it('should return all inventory items with the all filter', () => {
    fixture.detectChanges();

    component.selectedFilter = 'all';

    expect(component.filteredInventory.length).toBe(3);
  });

  it('should return only low-stock items with the low filter', () => {
    fixture.detectChanges();

    component.selectedFilter = 'low';

    expect(component.filteredInventory.length).toBe(1);
    expect(component.filteredInventory[0].productName)
      .toBe('Customer Access Test');
  });

  it('should return only out-of-stock items with the out filter', () => {
    fixture.detectChanges();

    component.selectedFilter = 'out';

    expect(component.filteredInventory.length).toBe(1);
    expect(component.filteredInventory[0].productName)
      .toBe('Wireless Mouse');
  });

  it('should reject an invalid stock adjustment', () => {
    fixture.detectChanges();

    component.selectedProductId = 7;
    component.quantityChange = 0;
    component.reason = 'Stock correction';

    component.adjustStock();

    expect(inventoryService.adjustStock).not.toHaveBeenCalled();
    expect(component.errorMessage).toContain(
      'non-zero quantity change'
    );
  });

  it('should successfully adjust stock and update inventory', () => {
    fixture.detectChanges();

    const updatedItem = {
      ...mockInventory[0],
      availableStock: 13,
      isLowStock: false
    };

    inventoryService.adjustStock.mockReturnValue(of(updatedItem));

    component.selectedProductId = 7;
    component.quantityChange = 5;
    component.reason = '  New stock received  ';

    component.adjustStock();

    expect(inventoryService.adjustStock).toHaveBeenCalledWith(7, {
      quantityChange: 5,
      reason: 'New stock received'
    });

    expect(component.inventory[0].availableStock).toBe(13);
    expect(component.inventory[0].isLowStock).toBe(false);
    expect(component.successMessage).toBe(
      'Stock adjusted successfully.'
    );
    expect(component.quantityChange).toBe(0);
    expect(component.reason).toBe('');
    expect(component.selectedProductId).toBeNull();
    expect(component.adjusting).toBe(false);
  });

  it('should handle stock adjustment API errors', () => {
    fixture.detectChanges();

    inventoryService.adjustStock.mockReturnValue(
      throwError(() => new Error('Adjustment failed'))
    );

    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => {});

    component.selectedProductId = 7;
    component.quantityChange = -2;
    component.reason = 'Damaged stock';

    component.adjustStock();

    expect(component.errorMessage).toContain(
      'Unable to adjust stock.'
    );
    expect(component.adjusting).toBe(false);

    consoleError.mockRestore();
  });

  it('should reload inventory when refresh is requested', () => {
    fixture.detectChanges();

    const previousCalls = inventoryService.getInventory.mock.calls.length;

    component.loadInventory();

    expect(inventoryService.getInventory).toHaveBeenCalledTimes(
      previousCalls + 1
    );
  });
});
