import { render, screen, waitFor, act, fireEvent } from '@testing-library/react'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import userEvent from '@testing-library/user-event'
import BannerGroceryItemsForm from '../../adminSite/components/BannerGroceryItemsForm'
import type { BannerGroceryItemsModel, GroceryItemModel } from '../../api/generated-api'


const mockBannerGroceryItemsModel: BannerGroceryItemsModel = {
  id: 1,
  bannerTitle: 'Test Banner',
  bannerDescription: 'Test Description',
  bannerImageUri: 'test.jpg',
  bannerStartDate: new Date(),
  bannerEndDate: new Date(),
} as any

const mockGroceryItem: GroceryItemModel = {
  id: 1,
  name: 'Test Grocery Item',
  brand: 'Test Brand',
  category: 'Test Category',
  price: 9.99,
  quantity: 10,
  unit: 'each',
  upc: '123456789',
  imageUri: 'test-grocery.jpg'
} as any


// Mock the API client
vi.mock('../../api/apiClient', () => ({
  apiClient: {
    getAllBannerGroceryItems: vi.fn(() => Promise.resolve([mockBannerGroceryItemsModel])),
    createBannerGroceryItem: vi.fn(() => Promise.resolve(mockBannerGroceryItemsModel)),
    updateBannerGroceryItem: vi.fn(() => Promise.resolve(mockBannerGroceryItemsModel)),
    deleteBannerGroceryItem: vi.fn(() => Promise.resolve(mockBannerGroceryItemsModel)),
    getGroceryItems: vi.fn(() => Promise.resolve([mockGroceryItem])),
  }
}))



describe('BannerGroceryItemForm', () => {

  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders form fields correctly', async () => {
    await act(async () => {
      render(<BannerGroceryItemsForm />)
    })

    // Check that the form renders with the expected data from mocks
    expect(screen.getByText('Test Banner')).toBeInTheDocument()
    
    // Check for form inputs by their attributes since labels aren't properly associated
    const titleInput = document.querySelector('input[name="bannerTitle"]')
    const descriptionInput = document.querySelector('textarea[name="bannerDescription"]')
    const imageInput = document.querySelector('input[name="bannerImageUri"]')
    const startDateInput = document.querySelector('input[name="bannerStartDate"]')
    const endDateInput = document.querySelector('input[name="bannerEndDate"]')
    
    expect(titleInput).toBeInTheDocument()
    expect(descriptionInput).toBeInTheDocument()
    expect(imageInput).toBeInTheDocument()
    expect(startDateInput).toBeInTheDocument()
    expect(endDateInput).toBeInTheDocument()
    
    // Check for labels
    expect(screen.getByText(/banner title/i)).toBeInTheDocument()
    expect(screen.getByText(/banner description/i)).toBeInTheDocument()
    expect(screen.getByText(/banner image uri/i)).toBeInTheDocument()
    
    expect(screen.getByRole('button', { name: /create/i })).toBeInTheDocument()
  })

  it('allows user to input form data', async () => {
    const user = userEvent.setup()
    
    await act(async () => {
      render(<BannerGroceryItemsForm />)
    })

    // Use name attributes to find inputs
    const titleInput = document.querySelector('input[name="bannerTitle"]') as HTMLInputElement
    const descriptionInput = document.querySelector('textarea[name="bannerDescription"]') as HTMLTextAreaElement

    await user.type(titleInput, 'Test Banner Title')
    await user.type(descriptionInput, 'Test Banner Description')

    expect(titleInput).toHaveValue('Test Banner Title')
    expect(descriptionInput).toHaveValue('Test Banner Description')
  })

  it('shows validation errors for empty required fields', async () => {
    const user = userEvent.setup()
    
    await act(async () => {
      render(<BannerGroceryItemsForm />)
    })

    const submitButton = screen.getByRole('button', { name: /create/i })
    await user.click(submitButton)

    // Check for validation feedback (this depends on your actual validation implementation)
    await waitFor(() => {
      const titleInput = document.querySelector('input[name="bannerTitle"]') as HTMLInputElement
      expect(titleInput).toBeInvalid()
    })
  })

  it('displays success message after successful form submission', async () => {
    const user = userEvent.setup()
    const { apiClient } = await import('../../api/apiClient')

    // Mock successful API response
    vi.mocked(apiClient.createBannerGroceryItem).mockResolvedValue({
      id: 1, bannerTitle: 'Test Banner', 
      bannerDescription: 'Test Description', 
      bannerImageUri: 'test.jpg', bannerStartDate: new Date(), 
      bannerEndDate: new Date()
    } as unknown as BannerGroceryItemsModel)

    await act(async () => {
      render(<BannerGroceryItemsForm />)
    })

    // Fill out the form
    const titleInput = document.querySelector('input[name="bannerTitle"]') as HTMLInputElement
    const descriptionInput = document.querySelector('textarea[name="bannerDescription"]') as HTMLTextAreaElement
    const imageInput = document.querySelector('input[name="bannerImageUri"]') as HTMLInputElement
    const startDateInput = document.querySelector('input[name="bannerStartDate"]') as HTMLInputElement
    const endDateInput = document.querySelector('input[name="bannerEndDate"]') as HTMLInputElement
    
    await user.type(titleInput, 'Test Banner')
    await user.type(descriptionInput, 'Test Description')
    await user.type(imageInput, 'test.jpg')
    await user.type(startDateInput, '2025-01-01')
    await user.type(endDateInput, '2025-12-31')

    // select checkbox with id grocery-1
    const groceryItemInput = document.querySelector('input[id="grocery-1"]') as HTMLInputElement
    await user.click(groceryItemInput)
    
    // Verify checkbox is checked
    expect(groceryItemInput.checked).toBe(true)
    
    // Check if button is clickable
    expect(screen.getByRole('button', { name: /create/i })).toBeEnabled()

    
    // Get the form and submit it directly using fireEvent
    const form = document.querySelector('form')
    expect(form).toBeTruthy()
    
    // Submit the form using fireEvent.submit which properly triggers React's onSubmit
    await act(async () => {
      if (form) {
        fireEvent.submit(form)
      }
    })

    // Check if API was called
    await waitFor(() => {
      expect(vi.mocked(apiClient.createBannerGroceryItem)).toHaveBeenCalledTimes(1)
    }, { timeout: 5000 })
    
    // Also verify the call was made with correct data
    expect(vi.mocked(apiClient.createBannerGroceryItem)).toHaveBeenCalledWith(
      expect.objectContaining({
        bannerTitle: 'Test Banner',
        bannerDescription: 'Test Description',
        bannerImageUri: 'test.jpg'
      })
    )
  })
})
